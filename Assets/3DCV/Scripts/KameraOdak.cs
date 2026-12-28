using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Marvel / Stark Lab 3D CV kamera geçiş, paralaks, raycast etkileşim ve kısayol kontrolcüsü.
/// (New Input System ile tam uyumlu.)
/// </summary>
public class KameraOdak : MonoBehaviour
{
    public static KameraOdak Ornek;

    [Header("Geçiş ve Paralaks Ayarları")]
    public float gecisHizi = 4.5f;
    public float paralaksGucu = 0.35f;
    public float paralaksYumusaklik = 5f;

    [Header("Hızlı Erişim Noktaları (1-5 Tuşları)")]
    public Transform[] bolumNoktalari;

    public bool OdaktaMi { get; private set; }
    public int AktifBolumIndex { get; private set; } = -1;

    public event Action<int> OnBolumDegisti;

    Vector3 _baslangicPos;
    Quaternion _baslangicRot;
    Vector3 _hedefPos;
    Quaternion _hedefRot;
    Vector3 _mevcutParalaks;

    Camera _cam;
    EtkilesimliObje _sonHover;

    void Awake()
    {
        Ornek = this;
        _cam = GetComponent<Camera>();
        _baslangicPos = transform.position;
        _baslangicRot = transform.rotation;
        _hedefPos = _baslangicPos;
        _hedefRot = _baslangicRot;
    }

    void Update()
    {
        Mouse mouse = Mouse.current;
        Keyboard kb = Keyboard.current;
        Vector2 mousePos = mouse != null ? mouse.position.ReadValue() : new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

        // Genel bakışta fare hareketine göre hafif sinematik paralaks
        Vector3 hedefParalaks = Vector3.zero;
        if (!OdaktaMi && Screen.width > 0 && Screen.height > 0)
        {
            float nx = Mathf.Clamp((mousePos.x / Screen.width - 0.5f) * 2f, -1f, 1f);
            float ny = Mathf.Clamp((mousePos.y / Screen.height - 0.5f) * 2f, -1f, 1f);
            hedefParalaks = (transform.right * nx * 0.65f + Vector3.up * ny * 0.35f) * paralaksGucu;
        }
        _mevcutParalaks = Vector3.Lerp(_mevcutParalaks, hedefParalaks, Time.deltaTime * paralaksYumusaklik);

        Vector3 hedefKonum = OdaktaMi ? _hedefPos : (_baslangicPos + _mevcutParalaks);
        transform.position = Vector3.Lerp(transform.position, hedefKonum, Time.deltaTime * gecisHizi);
        transform.rotation = Quaternion.Slerp(transform.rotation, _hedefRot, Time.deltaTime * gecisHizi);

        // 3D Obje Hover ve Tıklama (Input System uyumlu raycast)
        if (mouse != null && _cam != null)
        {
            bool uiUzerinde = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            EtkilesimliObje yeniHover = null;

            if (!uiUzerinde)
            {
                Ray ray = _cam.ScreenPointToRay(mousePos);
                if (Physics.Raycast(ray, out RaycastHit hit, 100f))
                    yeniHover = hit.collider.GetComponentInParent<EtkilesimliObje>();
            }

            if (yeniHover != _sonHover)
            {
                if (_sonHover != null) _sonHover.HoverAyarla(false);
                _sonHover = yeniHover;
                if (_sonHover != null) _sonHover.HoverAyarla(true);
            }

            if (!uiUzerinde && _sonHover != null && mouse.leftButton.wasPressedThisFrame)
            {
                Odaklan(_sonHover.kameraNoktasi, _sonHover.bolumIndex);
            }
        }

        // Kısayollar: ESC / 0 geri dön, 1-5 istasyonlara uç
        if (kb != null)
        {
            if (OdaktaMi && (kb.escapeKey.wasPressedThisFrame || kb.digit0Key.wasPressedThisFrame))
                GeriDon();

            Key[] sayiTuslari = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5 };
            if (bolumNoktalari != null)
            {
                for (int i = 0; i < bolumNoktalari.Length && i < sayiTuslari.Length; i++)
                {
                    if (kb[sayiTuslari[i]].wasPressedThisFrame)
                    {
                        BolumeGit(i);
                        break;
                    }
                }
            }
        }
    }

    public void Odaklan(Transform kameraNoktasi)
    {
        Odaklan(kameraNoktasi, -1);
    }

    public void Odaklan(Transform kameraNoktasi, int bolumIndex)
    {
        if (kameraNoktasi == null) return;
        _hedefPos = kameraNoktasi.position;
        _hedefRot = kameraNoktasi.rotation;
        OdaktaMi = true;
        AktifBolumIndex = bolumIndex;
        OnBolumDegisti?.Invoke(AktifBolumIndex);
    }

    public void BolumeGit(int index)
    {
        if (index < 0 || bolumNoktalari == null || index >= bolumNoktalari.Length)
        {
            GeriDon();
            return;
        }
        Odaklan(bolumNoktalari[index], index);
    }

    public void GeriDon()
    {
        _hedefPos = _baslangicPos;
        _hedefRot = _baslangicRot;
        OdaktaMi = false;
        AktifBolumIndex = -1;
        OnBolumDegisti?.Invoke(-1);
    }
}
