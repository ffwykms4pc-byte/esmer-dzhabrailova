using UnityEngine;

/// <summary>
/// Hologram halkalarını, panelleri ve Arc Reactor çekirdeğini yumuşak biçimde canlandırır.
/// </summary>
public class HoloAnimasyon : MonoBehaviour
{
    [Header("Dönüş (Derece / Saniye)")]
    public Vector3 donusHizi = Vector3.zero;

    [Header("Süzülme (Bobbing)")]
    public float suzulmeYuksekligi = 0f;
    public float suzulmeHizi = 1.6f;

    [Header("Nefes Alma Ölçeği")]
    public float olcekNabiz = 0f;
    public float olcekHizi = 2f;

    [Header("Parlama Nabzı")]
    public bool isikNabzi = false;
    public float minYogunluk = 0.8f;
    public float maxYogunluk = 1.4f;
    public float nabizHizi = 2.2f;

    Vector3 _baslangicPos;
    Vector3 _baslangicOlcek;
    Light _isik;
    float _faz;

    void Start()
    {
        _baslangicPos = transform.localPosition;
        _baslangicOlcek = transform.localScale;
        _isik = GetComponent<Light>();
        _faz = Random.Range(0f, Mathf.PI * 2f);
    }

    void Update()
    {
        if (donusHizi.sqrMagnitude > 0.0001f)
            transform.Rotate(donusHizi * Time.deltaTime, Space.Self);

        float t = Time.time;

        if (suzulmeYuksekligi > 0.0001f)
        {
            Vector3 pos = _baslangicPos;
            pos.y += Mathf.Sin(t * suzulmeHizi + _faz) * suzulmeYuksekligi;
            transform.localPosition = pos;
        }

        if (olcekNabiz > 0.0001f)
        {
            float s = 1f + Mathf.Sin(t * olcekHizi + _faz) * olcekNabiz;
            transform.localScale = _baslangicOlcek * s;
        }

        if (isikNabzi && _isik != null)
        {
            float k = (Mathf.Sin(t * nabizHizi + _faz) + 1f) * 0.5f;
            _isik.intensity = Mathf.Lerp(minYogunluk, maxYogunluk, k);
        }
    }
}
