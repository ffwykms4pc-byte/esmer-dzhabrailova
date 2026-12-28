using System.Collections;
using UnityEngine;

/// <summary>
/// Karakterin dinlenme kapsülünden kalkıp Stark komuta masasına yürümesini ve oturmasını sağlar.
/// </summary>
public class KarakterOturma : MonoBehaviour
{
    [Header("Komuta Sandalyesi Noktası")]
    public Transform bilgisayarOturmaNoktasi;
    public float hareketHizi = 2.0f;
    public float baslangicGecikmesi = 0.8f;
    public bool baslangictaGitsin = true;

    [Header("Animatör (İsteğe Bağlı)")]
    public Animator animator;
    public string oturmaParametresi = "Oturuyor";

    bool _hareketEdiyor = false;
    bool _oturduMu = false;
    Vector3 _oturmaBasePos;

    void Start()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (baslangictaGitsin)
            StartCoroutine(UyanVeOtur(baslangicGecikmesi));
    }

    void Update()
    {
        // Oturduktan sonra hafif canlı nefes alma hareketi
        if (_oturduMu)
        {
            Vector3 p = _oturmaBasePos;
            p.y += Mathf.Sin(Time.time * 2.1f) * 0.018f;
            transform.position = p;
        }
    }

    public void Uyan()
    {
        if (!_hareketEdiyor && !_oturduMu)
            StartCoroutine(UyanVeOtur(0f));
    }

    void OnMouseDown()
    {
        Uyan();
    }

    IEnumerator UyanVeOtur(float gecikme)
    {
        if (bilgisayarOturmaNoktasi == null) yield break;
        _hareketEdiyor = true;

        if (gecikme > 0f)
            yield return new WaitForSeconds(gecikme);

        // 1. Aşama: Kapsülden dik pozisyona kalk
        Vector3 basPos = transform.position;
        Quaternion basRot = transform.rotation;
        Vector3 kalkisPos = new Vector3(basPos.x + 0.5f, bilgisayarOturmaNoktasi.position.y, basPos.z - 0.85f);
        Quaternion dikRot = Quaternion.LookRotation((bilgisayarOturmaNoktasi.position - kalkisPos).normalized, Vector3.up);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 1.6f;
            float e = Mathf.SmoothStep(0f, 1f, t);
            transform.position = Vector3.Lerp(basPos, kalkisPos, e);
            transform.rotation = Quaternion.Slerp(basRot, dikRot, e);
            yield return null;
        }

        // 2. Aşama: Masadaki sandalyeye yürü
        Vector3 hedef = bilgisayarOturmaNoktasi.position;
        float mesafe = Vector3.Distance(transform.position, hedef);
        float sure = Mathf.Max(0.4f, mesafe / Mathf.Max(0.2f, hareketHizi));
        Vector3 araBas = transform.position;
        t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / sure;
            float e = Mathf.SmoothStep(0f, 1f, t);
            Vector3 pos = Vector3.Lerp(araBas, hedef, e);
            pos.y += Mathf.Abs(Mathf.Sin(t * Mathf.PI * 3f)) * 0.06f; // hafif yürüyüş sekmesi
            transform.position = pos;

            Quaternion bakis = t > 0.7f
                ? bilgisayarOturmaNoktasi.rotation
                : dikRot;
            transform.rotation = Quaternion.Slerp(transform.rotation, bakis, Time.deltaTime * 6f);
            yield return null;
        }

        transform.position = hedef;
        transform.rotation = bilgisayarOturmaNoktasi.rotation;
        _oturmaBasePos = hedef;
        _hareketEdiyor = false;
        _oturduMu = true;

        if (animator != null && !string.IsNullOrEmpty(oturmaParametresi))
            animator.SetBool(oturmaParametresi, true);
    }
}
