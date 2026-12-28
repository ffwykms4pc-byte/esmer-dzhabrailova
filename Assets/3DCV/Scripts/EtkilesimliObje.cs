using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Tıklanabilir 3D istasyon objesi. Hover'da parlar ve hafif büyür, tıklanınca kamerayı odaklar.
/// </summary>
public class EtkilesimliObje : MonoBehaviour
{
    [Header("Kamera Nereye Yaklaşsın?")]
    public Transform kameraNoktasi;

    [Header("Bölüm Bilgisi")]
    public int bolumIndex = -1;
    public string etiketBaslik = "İSTASYON";
    public string etiketAltBaslik = "İncelemek için tıkla";
    public Color vurguRengi = new Color(0f, 0.85f, 1f);

    [Header("Hover Efektleri")]
    public float hoverOlcekCarpani = 1.05f;
    public float emisyonCarpani = 2.2f;

    [Header("Objenin Üzerindeki Resim (İsteğe Bağlı)")]
    public Texture2D yuzeyResmi;

    Vector3 _baslangicOlcek;
    bool _hover = false;
    Renderer[] _rendererlar;
    Color[] _orijinalEmisyonlar;
    bool[] _emisyonVardi;

    void Start()
    {
        _baslangicOlcek = transform.localScale;

        if (yuzeyResmi != null)
        {
            Renderer r = GetComponent<Renderer>();
            if (r != null)
                r.material.mainTexture = yuzeyResmi;
        }

        _rendererlar = GetComponentsInChildren<Renderer>();
        _orijinalEmisyonlar = new Color[_rendererlar.Length];
        _emisyonVardi = new bool[_rendererlar.Length];

        for (int i = 0; i < _rendererlar.Length; i++)
        {
            Material m = _rendererlar[i].material;
            if (m.HasProperty("_EmissionColor"))
            {
                _emisyonVardi[i] = true;
                _orijinalEmisyonlar[i] = m.GetColor("_EmissionColor");
            }
        }
    }

    void Update()
    {
        Vector3 hedefOlcek = _hover ? _baslangicOlcek * hoverOlcekCarpani : _baslangicOlcek;
        transform.localScale = Vector3.Lerp(transform.localScale, hedefOlcek, Time.deltaTime * 10f);
    }

    public void HoverAyarla(bool aktif)
    {
        _hover = aktif;
        EmisyonAyarla(aktif);

        if (MarvelCVUI.Ornek != null)
        {
            if (aktif) MarvelCVUI.Ornek.HoverGoster(etiketBaslik, etiketAltBaslik, vurguRengi);
            else MarvelCVUI.Ornek.HoverGizle();
        }
    }

    void OnMouseEnter()
    {
        if (PointerUIUzerindeMi()) return;
        HoverAyarla(true);
    }

    void OnMouseExit()
    {
        HoverAyarla(false);
    }

    void OnMouseDown()
    {
        if (PointerUIUzerindeMi()) return;

        if (KameraOdak.Ornek != null)
            KameraOdak.Ornek.Odaklan(kameraNoktasi, bolumIndex);
    }

    void EmisyonAyarla(bool aktif)
    {
        if (_rendererlar == null) return;
        for (int i = 0; i < _rendererlar.Length; i++)
        {
            if (!_emisyonVardi[i]) continue;
            Material m = _rendererlar[i].material;
            if (aktif)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", _orijinalEmisyonlar[i] + vurguRengi * (0.45f * emisyonCarpani * 0.5f));
            }
            else
            {
                m.SetColor("_EmissionColor", _orijinalEmisyonlar[i]);
            }
        }
    }

    bool PointerUIUzerindeMi()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
