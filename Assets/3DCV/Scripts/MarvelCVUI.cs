using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Stark / S.H.I.E.L.D. temalı holografik 3D CV arayüzü (tüm veriler Inspector'dan düzenlenebilir).
/// </summary>
public class MarvelCVUI : MonoBehaviour
{
    public static MarvelCVUI Ornek;

    [Serializable]
    public class YetenekVerisi
    {
        public string ad;
        public string kategori;
        [Range(1, 20)] public int puan = 18;
        public Color barRengi = new Color(0f, 0.85f, 1f);
    }

    [Serializable]
    public class EvrenPortali
    {
        public string yil;
        public string evrenAdi;
        public string baslik;
        [TextArea(2, 5)] public string aciklama;
        public Color portalRengi = new Color(0.96f, 0.72f, 0.12f);
    }

    [Serializable]
    public class BolumVerisi
    {
        public string kisaAd;
        public string karakterAdi;
        public string kod;
        public string baslik;
        public string altBaslik;
        [TextArea(5, 16)] public string icerik;
        public Color vurguRengi = new Color(0f, 0.85f, 1f);
        public bool yetenekBarlariGoster = false;
        public bool evrenPortallariGoster = false;
        public Sprite gorsel;
    }

    [Header("Kimlik Bilgisi")]
    public string tamAd = "ESMER JABREYILOVA";
    public string unvan = "STARK LAB • UNITY / WEBGL & EĞİTİM TEKNOLOĞU";

    [Header("İletişim Linkleri")]
    public string emailAdresi = "jabrayilovaesmer2006@gmail.com";
    public string linkedinUrl = "https://www.linkedin.com/in/esmer-jabrayilova-b86791395/";
    public string instagramUrl = "https://www.instagram.com/20jabrayilova06/?hl=tr";

    [Header("Bölümler (1-5)")]
    public List<BolumVerisi> bolumler = new List<BolumVerisi>();

    [Header("Yetenekler (FM 1-20 Ölçeği)")]
    public List<YetenekVerisi> yetenekler = new List<YetenekVerisi>();

    [Header("Doctor Strange Çoklu Evren Zaman Çizelgesi")]
    public List<EvrenPortali> evrenPortallari = new List<EvrenPortali>();

    Font _font;
    CanvasGroup _kartGroup;
    RectTransform _kartRect;
    Image _kartUstSerit;
    Image _kartSolSerit;
    Image _kartArkaGlow;
    Text _kartKod;
    Text _kartBaslik;
    Text _kartAltBaslik;
    Text _kartIcerik;
    Image _kartGorsel;
    GameObject _kartGorselKutusu;
    RectTransform _yetenekAlani;
    GameObject _iletisimAlani;
    GameObject _evrenAlani;
    GameObject _girisOverlay;
    CanvasGroup _girisGroup;
    bool _girisKapandi = false;
    Text _muzikBtnText;
    Text _evrenBaslikText;
    Text _evrenAciklamaText;
    Image _evrenKenar;
    Image[] _evrenBtnKenar;
    List<Image> _yetenekBarDolu = new List<Image>();
    List<float> _yetenekHedefOran = new List<float>();

    Text _durumYazi;
    Image _durumNokta;
    Button[] _navButonlari;
    Image[] _navAltCizgi;
    Image[] _heroKartKenar;

    int _aktifIndex = -1;
    bool _hoverAktif = false;
    string _hoverMetin = "";
    Color _hoverRenk = new Color(0f, 0.85f, 1f);

    static readonly Color RenkKoyuLacivert = new Color(0.03f, 0.05f, 0.11f, 0.90f);
    static readonly Color RenkPanelUst = new Color(0.05f, 0.08f, 0.16f, 0.88f);
    static readonly Color RenkCyan = new Color(0.0f, 0.85f, 1.0f, 1f);
    static readonly Color RenkKirmizi = new Color(0.90f, 0.14f, 0.18f, 1f);
    static readonly Color RenkAltin = new Color(0.96f, 0.72f, 0.12f, 1f);
    static readonly Color RenkAcikYazi = new Color(0.94f, 0.96f, 1.0f, 1f);
    static readonly Color RenkSolukYazi = new Color(0.66f, 0.76f, 0.88f, 1f);

    void Awake()
    {
        Ornek = this;

        if (bolumler == null || bolumler.Count == 0)
            VarsayilanVerileriYukle();

        EventSystemKontrolEt();
        _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (GetComponent<MarvelMuzik>() == null)
            gameObject.AddComponent<MarvelMuzik>();
        HUDOlustur();
    }

    void Start()
    {
        if (KameraOdak.Ornek != null)
            KameraOdak.Ornek.OnBolumDegisti += BolumSecildi;

        BolumSecildi(-1);
    }

    void OnDestroy()
    {
        if (KameraOdak.Ornek != null)
            KameraOdak.Ornek.OnBolumDegisti -= BolumSecildi;
    }

    void Update()
    {
        if (_kartGroup == null) return;

        bool acik = _aktifIndex >= 0;
        float hedefAlpha = acik ? 1f : 0f;
        _kartGroup.alpha = Mathf.Lerp(_kartGroup.alpha, hedefAlpha, Time.deltaTime * 8f);
        _kartGroup.blocksRaycasts = acik && _kartGroup.alpha > 0.25f;
        _kartGroup.interactable = acik;

        if (_kartRect != null)
        {
            float hedefX = acik ? -34f : 48f;
            Vector2 ap = _kartRect.anchoredPosition;
            ap.x = Mathf.Lerp(ap.x, hedefX, Time.deltaTime * 8f);
            _kartRect.anchoredPosition = ap;
        }

        // Yetenek barlarını yumuşak doldur
        if (acik && _yetenekAlani != null && _yetenekAlani.gameObject.activeSelf)
        {
            for (int i = 0; i < _yetenekBarDolu.Count; i++)
            {
                float hedef = _yetenekHedefOran[i];
                _yetenekBarDolu[i].fillAmount = Mathf.Lerp(_yetenekBarDolu[i].fillAmount, hedef, Time.deltaTime * 6f);
            }
        }

        // Giriş ekranı yumuşak kapanış
        if (_girisKapandi && _girisGroup != null && _girisOverlay != null && _girisOverlay.activeSelf)
        {
            _girisGroup.alpha = Mathf.Lerp(_girisGroup.alpha, 0f, Time.deltaTime * 7f);
            if (_girisGroup.alpha < 0.02f)
                _girisOverlay.SetActive(false);
        }
    }

    public void VarsayilanVerileriYukle()
    {
        bolumler = new List<BolumVerisi>
        {
            new BolumVerisi
            {
                kisaAd = "HAKKIMDA",
                karakterAdi = "DR. STRANGE",
                kod = "ZAMAN TAŞI // MULTIVERSE // 01",
                baslik = "HAKKIMDA",
                altBaslik = "Doktor Strange ile Çoklu Evren Yolculuğum",
                vurguRengi = RenkAltin,
                evrenPortallariGoster = true,
                icerik =
                    "Merhaba, ben Esmer Jabreyilova!\n" +
                    "Doktor Strange Zaman Taşı ile hayatımın farklı evrenlerini geziyor — yukarıdaki bir yıl portalına tıkla ve o evrene geç!\n\n" +
                    "BİLDİĞİM DİLLER\n" +
                    "• Azerbaycanca — Anadil (Native)\n" +
                    "• Rusça — Anadil (Native)\n" +
                    "• Türkçe — İleri Seviye (C2)\n" +
                    "• İngilizce — İleri Seviye (C1)\n\n" +
                    "VİZYON\n" +
                    "Hayal et, kodla, hayat ver! Grafik tasarım, dijital pazarlama ve Unity 3D ile yaratıcı deneyimler üretmek."
            },
            new BolumVerisi
            {
                kisaAd = "EĞİTİM",
                karakterAdi = "IRON MAN",
                kod = "STARK AKADEMİ KAYDI // 02",
                baslik = "EĞİTİM",
                altBaslik = "Bursa Uludağ Üniversitesi • 2024 - 2028",
                vurguRengi = RenkCyan,
                icerik =
                    "BURSA ULUDAĞ ÜNİVERSİTESİ\n" +
                    "Eğitim Fakültesi\n" +
                    "Bilgisayar ve Öğretim Teknolojileri Öğretmenliği (BÖTE)\n\n" +
                    "Durum: Lisans / Devam Ediyor (2024 - 2028)\n\n" +
                    "ODAK DERSLERİ & ALANLAR\n" +
                    "• Bilgisayar Bilimleri & Algoritma Temelleri\n" +
                    "• Eğitim Teknolojileri & Dijital Öğrenme\n" +
                    "• Materyal Tasarımı & Eğitimde Multimedya\n" +
                    "• Grafik Tasarım & Görsel İletişim (UI/UX)\n" +
                    "• Oyunlaştırma (Gamification) & Eğitsel Oyunlar\n" +
                    "• Temel Programlama, C#, HTML5, CSS3 & Unity 3D"
            },
            new BolumVerisi
            {
                kisaAd = "DENEYİM",
                karakterAdi = "SPIDER-MAN",
                kod = "GÖREV ARŞİVİ // 03",
                baslik = "DENEYİM & PROJELER",
                altBaslik = "Aktif Görevler & Kullanılan Teknolojiler",
                vurguRengi = RenkKirmizi,
                icerik =
                    "KARİYER HEDEFİ\n" +
                    "Kariyerimin başlangıç aşamasındayım. Grafik tasarım, dijital içerik üretimi, eğitim teknolojileri ve Unity oyun geliştirme alanlarında aktif olarak uygulamalı projeler üretiyorum.\n\n" +
                    "ÖNE ÇIKAN PROJELER\n" +
                    "• EduEscape — Eğitim teknolojileri odaklı etkileşimli öğrenme ve oyunlaştırma projesi.\n" +
                    "• Magic Island — Unity tabanlı 3D oyun geliştirme projesi.\n" +
                    "• Marvel 3D CV — WebGL uyumlu, etkileşimli 3D portfolyo ve CV deneyimi.\n\n" +
                    "KULLANDIĞIM ARAÇLAR\n" +
                    "Unity & C# • Visual Studio Code • mBlock • Scratch • Canva • Photopea • CapCut • 3D Modelleme"
            },
            new BolumVerisi
            {
                kisaAd = "YETENEKLER",
                karakterAdi = "CAPT. MARVEL",
                kod = "GÜÇ MATRİSİ // 04",
                baslik = "YETENEKLER",
                altBaslik = "FM 1-20 Performans Derecelendirmesi",
                vurguRengi = RenkCyan,
                yetenekBarlariGoster = true,
                icerik = "18-20: Seçkin   •   15-17: İyi   •   10-14: Gelişime Açık"
            },
            new BolumVerisi
            {
                kisaAd = "SERTİFİKALAR",
                karakterAdi = "CAPT. AMERICA",
                kod = "ŞEREF & İLETİŞİM // 05",
                baslik = "SERTİFİKALAR & İLETİŞİM",
                altBaslik = "Ödüller, Organizasyon & İletişim",
                vurguRengi = RenkAltin,
                icerik =
                    "SERTİFİKALAR & DİPLOMALAR\n" +
                    "★ Startech'25 — Etkinlik kapsamında kazanılan sertifika (2025)\n" +
                    "◆ Çocukluk Dönemi Dans Diplomaları — Sahne ve yarışma başarıları\n" +
                    "◆ Azerbaycan Etkinlik Sertifikaları — Kültürel etkinlik & halk dansı organizasyonları\n\n" +
                    "İLETİŞİM BİLGİLERİ\n" +
                    "• E-posta: jabrayilovaesmer2006@gmail.com\n" +
                    "• LinkedIn: esmer-jabrayilova-b86791395\n" +
                    "• Instagram: @20jabrayilova06\n" +
                    "• Konum: Bursa, Türkiye (Uludağ Üni. BÖTE)"
            }
        };

        yetenekler = new List<YetenekVerisi>
        {
            new YetenekVerisi { ad = "Grafik Tasarım", kategori = "Yaratıcılık • Görsel Kimlik", puan = 20, barRengi = RenkCyan },
            new YetenekVerisi { ad = "Öğrenme & Adaptasyon", kategori = "Kişisel • Gelişime Açık", puan = 20, barRengi = new Color(0.20f, 0.90f, 0.62f) },
            new YetenekVerisi { ad = "Oyun Geliştirme", kategori = "Teknik • Unity & Algoritma", puan = 19, barRengi = RenkAltin },
            new YetenekVerisi { ad = "Eğitim Teknolojileri", kategori = "Zihinsel • EduEscape & mBlock", puan = 19, barRengi = RenkCyan },
            new YetenekVerisi { ad = "Dijital Pazarlama", kategori = "Yaratıcılık • Sosyal Medya", puan = 18, barRengi = RenkKirmizi },
            new YetenekVerisi { ad = "Yaratıcı Kodlama", kategori = "Teknik • Scratch & VS Code", puan = 17, barRengi = RenkAltin }
        };

        evrenPortallari = new List<EvrenPortali>
        {
            new EvrenPortali
            {
                yil = "2011",
                evrenAdi = "EVREN-2011 • PORTAL I",
                baslik = "2011 — 1. Sınıfa Başlangıç",
                aciklama = "Doktor Strange altın portalı açtı ve 2011 evrenine adım attı: Okul sırasındaki ilk gün, öğrenme ve keşfetme tutkusunun kıvılcımı burada başladı.",
                portalRengi = new Color(0.96f, 0.72f, 0.12f)
            },
            new EvrenPortali
            {
                yil = "2022",
                evrenAdi = "EVREN-2022 • PORTAL II",
                baslik = "2022 — Büyük Sınav Evreni",
                aciklama = "Doktor Strange zaman geçidinden 2022 evrenine geçti: Yoğun hazırlık, azim ve önemli sınavlarla dolu dönüm noktası başarıyla aşıldı.",
                portalRengi = new Color(0.0f, 0.85f, 1.0f)
            },
            new EvrenPortali
            {
                yil = "2024 M",
                evrenAdi = "EVREN-2024 • PORTAL III",
                baslik = "2024 — Mezuniyet Kutlaması",
                aciklama = "Doktor Strange lise evreninin final portalında: 2024 yılında mezuniyetimiz oldu, bir çağ kapandı ve yepyeni bir macera için kapılar aralandı.",
                portalRengi = new Color(0.90f, 0.18f, 0.24f)
            },
            new EvrenPortali
            {
                yil = "2024 Ü",
                evrenAdi = "EVREN-2024+ • ANA EVREN",
                baslik = "2024 — Üniversiteye Giriş (BÖTE)",
                aciklama = "Doktor Strange ana evrene ulaştı: Bursa Uludağ Üniversitesi Bilgisayar ve Öğretim Teknolojileri Öğretmenliği (BÖTE) bölümünde teknoloji, tasarım ve 3D dünyalar inşa ediliyor!",
                portalRengi = new Color(0.16f, 0.90f, 0.58f)
            }
        };
    }

    public void BolumSecildi(int index)
    {
        _aktifIndex = index;

        if (_navButonlari != null)
        {
            for (int i = 0; i < _navButonlari.Length; i++)
            {
                bool secili = (i - 1) == index;
                if (_navAltCizgi != null && i < _navAltCizgi.Length && _navAltCizgi[i] != null)
                {
                    Color c = secili
                        ? (index >= 0 && index < bolumler.Count ? bolumler[index].vurguRengi : RenkKirmizi)
                        : new Color(1f, 1f, 1f, 0.08f);
                    _navAltCizgi[i].color = c;
                }
            }
        }

        if (_heroKartKenar != null)
        {
            for (int i = 0; i < _heroKartKenar.Length; i++)
            {
                if (_heroKartKenar[i] == null) continue;
                bool secili = i == index;
                Color c = i < bolumler.Count ? bolumler[i].vurguRengi : RenkCyan;
                _heroKartKenar[i].color = secili ? c : new Color(c.r, c.g, c.b, 0.25f);
            }
        }

        if (index < 0 || index >= bolumler.Count)
        {
            DurumGuncelle(false);
            return;
        }

        BolumVerisi b = bolumler[index];
        _kartKod.text = b.kod;
        _kartKod.color = b.vurguRengi;
        _kartBaslik.text = b.baslik;
        _kartAltBaslik.text = b.altBaslik;
        _kartIcerik.text = b.icerik;
        _kartUstSerit.color = b.vurguRengi;
        _kartSolSerit.color = b.vurguRengi;

        Color glowCol = b.vurguRengi;
        glowCol.a = 0.09f;
        _kartArkaGlow.color = glowCol;

        // İsteğe bağlı görsel slotu
        if (b.gorsel != null)
        {
            _kartGorselKutusu.SetActive(true);
            _kartGorsel.sprite = b.gorsel;
        }
        else
        {
            _kartGorselKutusu.SetActive(false);
        }

        // Yetenek barları
        _yetenekAlani.gameObject.SetActive(b.yetenekBarlariGoster);
        if (b.yetenekBarlariGoster)
        {
            for (int i = 0; i < _yetenekBarDolu.Count; i++)
                _yetenekBarDolu[i].fillAmount = 0f;
        }

        if (_evrenAlani != null)
        {
            _evrenAlani.SetActive(b.evrenPortallariGoster);
            if (b.evrenPortallariGoster)
                EvrenSec(0);
        }

        if (_iletisimAlani != null)
            _iletisimAlani.SetActive(index == bolumler.Count - 1);

        DurumGuncelle(false);
    }

    public void HoverGoster(string baslik, string altBaslik, Color renk)
    {
        _hoverAktif = true;
        _hoverMetin = $"{baslik}  —  {altBaslik}  (Tıkla)";
        _hoverRenk = renk;
        DurumGuncelle(true);
    }

    public void HoverGizle()
    {
        _hoverAktif = false;
        DurumGuncelle(false);
    }

    void DurumGuncelle(bool hover)
    {
        if (_durumYazi == null) return;

        if (_aktifIndex >= 0)
        {
            _durumYazi.text = "ESC veya 0: Üsse Dön  •  1-5: İstasyonlar Arası Geçiş";
            _durumNokta.color = bolumler[_aktifIndex].vurguRengi;
        }
        else if (hover && _hoverAktif)
        {
            _durumYazi.text = _hoverMetin;
            _durumNokta.color = _hoverRenk;
        }
        else
        {
            _durumYazi.text = "Bir 3D istasyona tıkla  •  1-5: Hızlı geçiş  •  ESC: Genel görünüm";
            _durumNokta.color = RenkCyan;
        }
    }

    void EventSystemKontrolEt()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }
    }

    void HUDOlustur()
    {
        GameObject canvasObj = new GameObject("Marvel_HUD_Canvas");
        canvasObj.transform.SetParent(transform, false);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // --- ÜST BAR ---
        GameObject ustBar = PanelOlustur("Ust_Bar", canvasObj.transform,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, 0f), new Vector2(0f, 76f), RenkPanelUst);

        // Kırmızı + Cyan ince alt çizgi
        Image ustCizgi = PanelOlustur("Ust_Cizgi", ustBar.transform,
            new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
            Vector2.zero, new Vector2(0f, 3f), RenkKirmizi).GetComponent<Image>();
        ustCizgi.raycastTarget = false;

        // Sol Marka Amblemi (A)
        GameObject rozet = PanelOlustur("Rozet_A", ustBar.transform,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(28f, 0f), new Vector2(44f, 44f), RenkKirmizi);
        Text rozetText = YaziOlustur("A", rozet.transform, "A", 26, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        TamKapla(rozetText.rectTransform);

        Text adText = YaziOlustur("Ad", ustBar.transform, tamAd, 20, FontStyle.Bold, RenkAcikYazi, TextAnchor.MiddleLeft);
        adText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        adText.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        adText.rectTransform.pivot = new Vector2(0f, 0.5f);
        adText.rectTransform.anchoredPosition = new Vector2(86f, 11f);
        adText.rectTransform.sizeDelta = new Vector2(460f, 28f);

        Text unvanText = YaziOlustur("Unvan", ustBar.transform, unvan, 12, FontStyle.Bold, RenkCyan, TextAnchor.MiddleLeft);
        unvanText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        unvanText.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        unvanText.rectTransform.pivot = new Vector2(0f, 0.5f);
        unvanText.rectTransform.anchoredPosition = new Vector2(86f, -13f);
        unvanText.rectTransform.sizeDelta = new Vector2(440f, 22f);

        // Üst Bar Hızlı İletişim Linkleri (Her zaman erişilebilir)
        GameObject ustIletisim = new GameObject("Ust_Iletisim", typeof(RectTransform));
        ustIletisim.transform.SetParent(ustBar.transform, false);
        RectTransform uiRt = ustIletisim.GetComponent<RectTransform>();
        uiRt.anchorMin = new Vector2(0f, 0.5f);
        uiRt.anchorMax = new Vector2(0f, 0.5f);
        uiRt.pivot = new Vector2(0f, 0.5f);
        uiRt.anchoredPosition = new Vector2(465f, 0f);
        uiRt.sizeDelta = new Vector2(315f, 36f);

        HorizontalLayoutGroup uiHlg = ustIletisim.AddComponent<HorizontalLayoutGroup>();
        uiHlg.spacing = 8f;
        uiHlg.childAlignment = TextAnchor.MiddleLeft;
        uiHlg.childControlWidth = true;
        uiHlg.childControlHeight = true;
        uiHlg.childForceExpandWidth = true;
        uiHlg.childForceExpandHeight = true;

        LinkButonuEkle(ustIletisim.transform, "E-POSTA", RenkCyan, () => Application.OpenURL($"mailto:{emailAdresi}"));
        LinkButonuEkle(ustIletisim.transform, "LINKEDIN", RenkAltin, () => Application.OpenURL(linkedinUrl));
        LinkButonuEkle(ustIletisim.transform, "INSTAGRAM", RenkKirmizi, () => Application.OpenURL(instagramUrl));

        // Sağ Navigasyon Butonları
        int toplamNav = 1 + bolumler.Count;
        _navButonlari = new Button[toplamNav];
        _navAltCizgi = new Image[toplamNav];

        GameObject navSatir = new GameObject("Nav_Satir", typeof(RectTransform));
        navSatir.transform.SetParent(ustBar.transform, false);
        RectTransform navRt = navSatir.GetComponent<RectTransform>();
        navRt.anchorMin = new Vector2(1f, 0.5f);
        navRt.anchorMax = new Vector2(1f, 0.5f);
        navRt.pivot = new Vector2(1f, 0.5f);
        navRt.anchoredPosition = new Vector2(-24f, 0f);
        navRt.sizeDelta = new Vector2(760f, 52f);

        HorizontalLayoutGroup hlg = navSatir.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 8f;
        hlg.childAlignment = TextAnchor.MiddleRight;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = true;

        for (int i = 0; i < toplamNav; i++)
        {
            int bolumIdx = i - 1;
            string etiket = i == 0 ? "ÜS" : bolumler[bolumIdx].kisaAd;
            Color cizgiRenk = i == 0 ? RenkKirmizi : bolumler[bolumIdx].vurguRengi;

            GameObject btnObj = PanelOlustur($"Nav_{etiket}", navSatir.transform,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(124f, 44f), new Color(0.08f, 0.13f, 0.24f, 0.78f));

            LayoutElement le = btnObj.AddComponent<LayoutElement>();
            le.preferredWidth = i == 0 ? 74f : (etiket.Length > 9 ? 148f : 122f);
            le.preferredHeight = 44f;

            Button btn = btnObj.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = new Color(0.08f, 0.13f, 0.24f, 0.78f);
            cb.highlightedColor = new Color(0.14f, 0.24f, 0.42f, 0.96f);
            cb.pressedColor = new Color(cizgiRenk.r * 0.6f, cizgiRenk.g * 0.6f, cizgiRenk.b * 0.6f, 1f);
            cb.selectedColor = cb.highlightedColor;
            btn.colors = cb;

            int captured = bolumIdx;
            btn.onClick.AddListener(() =>
            {
                if (KameraOdak.Ornek != null)
                {
                    if (captured < 0) KameraOdak.Ornek.GeriDon();
                    else KameraOdak.Ornek.BolumeGit(captured);
                }
            });

            Text bt = YaziOlustur("Label", btnObj.transform, etiket, 13, FontStyle.Bold, RenkAcikYazi, TextAnchor.MiddleCenter);
            TamKapla(bt.rectTransform);

            Image alt = PanelOlustur("AltCizgi", btnObj.transform,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
                Vector2.zero, new Vector2(0f, 3f), new Color(1f, 1f, 1f, 0.08f)).GetComponent<Image>();
            alt.raycastTarget = false;

            _navButonlari[i] = btn;
            _navAltCizgi[i] = alt;
        }

        // --- SAĞ HOLOGRAFİK DOSYA KARTI ---
        GameObject kartObj = PanelOlustur("Dossier_Card", canvasObj.transform,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
            new Vector2(48f, -12f), new Vector2(560f, 760f), RenkKoyuLacivert);

        _kartRect = kartObj.GetComponent<RectTransform>();
        _kartGroup = kartObj.AddComponent<CanvasGroup>();
        _kartGroup.alpha = 0f;
        _kartGroup.blocksRaycasts = false;

        _kartArkaGlow = PanelOlustur("Glow_Wash", kartObj.transform,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero, new Color(0f, 0.85f, 1f, 0.08f)).GetComponent<Image>();
        _kartArkaGlow.raycastTarget = false;

        _kartUstSerit = PanelOlustur("Ust_Serit", kartObj.transform,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
            Vector2.zero, new Vector2(0f, 5f), RenkCyan).GetComponent<Image>();
        _kartUstSerit.raycastTarget = false;

        _kartSolSerit = PanelOlustur("Sol_Serit", kartObj.transform,
            new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f),
            Vector2.zero, new Vector2(4f, 0f), RenkCyan).GetComponent<Image>();
        _kartSolSerit.raycastTarget = false;

        // Kart içi başlık alanı
        _kartKod = YaziOlustur("Kod", kartObj.transform, "S.H.I.E.L.D. DOSYA // 01", 13, FontStyle.Bold, RenkCyan, TextAnchor.UpperLeft);
        _kartKod.rectTransform.anchorMin = new Vector2(0f, 1f);
        _kartKod.rectTransform.anchorMax = new Vector2(1f, 1f);
        _kartKod.rectTransform.pivot = new Vector2(0f, 1f);
        _kartKod.rectTransform.anchoredPosition = new Vector2(32f, -26f);
        _kartKod.rectTransform.sizeDelta = new Vector2(-64f, 24f);

        _kartBaslik = YaziOlustur("Baslik", kartObj.transform, "HAKKIMDA", 34, FontStyle.Bold, RenkAcikYazi, TextAnchor.UpperLeft);
        _kartBaslik.rectTransform.anchorMin = new Vector2(0f, 1f);
        _kartBaslik.rectTransform.anchorMax = new Vector2(1f, 1f);
        _kartBaslik.rectTransform.pivot = new Vector2(0f, 1f);
        _kartBaslik.rectTransform.anchoredPosition = new Vector2(32f, -52f);
        _kartBaslik.rectTransform.sizeDelta = new Vector2(-64f, 44f);

        _kartAltBaslik = YaziOlustur("AltBaslik", kartObj.transform, "", 14, FontStyle.Normal, RenkSolukYazi, TextAnchor.UpperLeft);
        _kartAltBaslik.rectTransform.anchorMin = new Vector2(0f, 1f);
        _kartAltBaslik.rectTransform.anchorMax = new Vector2(1f, 1f);
        _kartAltBaslik.rectTransform.pivot = new Vector2(0f, 1f);
        _kartAltBaslik.rectTransform.anchoredPosition = new Vector2(32f, -98f);
        _kartAltBaslik.rectTransform.sizeDelta = new Vector2(-64f, 26f);

        Image ayirici = PanelOlustur("Ayirici", kartObj.transform,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -132f), new Vector2(-64f, 2f), new Color(1f, 1f, 1f, 0.14f)).GetComponent<Image>();
        ayirici.raycastTarget = false;

        // Kaydırılabilir içerik alanı
        GameObject scrollObj = new GameObject("Icerik_Scroll", typeof(RectTransform), typeof(ScrollRect), typeof(RectMask2D));
        scrollObj.transform.SetParent(kartObj.transform, false);
        RectTransform scrollRt = scrollObj.GetComponent<RectTransform>();
        scrollRt.anchorMin = Vector2.zero;
        scrollRt.anchorMax = Vector2.one;
        scrollRt.offsetMin = new Vector2(30f, 88f);
        scrollRt.offsetMax = new Vector2(-30f, -148f);

        GameObject contentObj = new GameObject("Content", typeof(RectTransform));
        contentObj.transform.SetParent(scrollObj.transform, false);
        RectTransform contentRt = contentObj.GetComponent<RectTransform>();
        contentRt.anchorMin = new Vector2(0f, 1f);
        contentRt.anchorMax = new Vector2(1f, 1f);
        contentRt.pivot = new Vector2(0.5f, 1f);
        contentRt.anchoredPosition = Vector2.zero;
        contentRt.sizeDelta = new Vector2(0f, 0f);

        VerticalLayoutGroup vlg = contentObj.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 16f;
        vlg.childAlignment = TextAnchor.UpperLeft;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        ContentSizeFitter csf = contentObj.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect sr = scrollObj.GetComponent<ScrollRect>();
        sr.content = contentRt;
        sr.horizontal = false;
        sr.vertical = true;
        sr.movementType = ScrollRect.MovementType.Clamped;
        sr.scrollSensitivity = 28f;

        // Marvel Karakter Kartı Görseli (tam beyaz renk ile net görünüm)
        _kartGorselKutusu = PanelOlustur("Gorsel_Kutu", contentObj.transform,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(0f, 330f), new Color(0f, 0f, 0f, 0.35f));
        LayoutElement gle = _kartGorselKutusu.AddComponent<LayoutElement>();
        gle.preferredHeight = 330f;

        GameObject gorselImgObj = PanelOlustur("Gorsel_Img", _kartGorselKutusu.transform,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero, Color.white);
        _kartGorsel = gorselImgObj.GetComponent<Image>();
        _kartGorsel.preserveAspect = true;
        _kartGorsel.raycastTarget = false;
        _kartGorselKutusu.SetActive(false);

        // Yetenek barları alanı
        GameObject yetenekObj = new GameObject("Yetenek_Barlari", typeof(RectTransform));
        yetenekObj.transform.SetParent(contentObj.transform, false);
        _yetenekAlani = yetenekObj.GetComponent<RectTransform>();
        VerticalLayoutGroup yvlg = yetenekObj.AddComponent<VerticalLayoutGroup>();
        yvlg.spacing = 14f;
        yvlg.childControlWidth = true;
        yvlg.childControlHeight = true;
        yvlg.childForceExpandWidth = true;
        yvlg.childForceExpandHeight = false;

        _yetenekBarDolu.Clear();
        _yetenekHedefOran.Clear();

        foreach (YetenekVerisi y in yetenekler)
        {
            GameObject satir = PanelOlustur($"Yetenek_{y.ad}", yetenekObj.transform,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(0f, 66f), new Color(0.08f, 0.13f, 0.24f, 0.72f));
            LayoutElement yle = satir.AddComponent<LayoutElement>();
            yle.preferredHeight = 66f;

            Text yAd = YaziOlustur("Ad", satir.transform, y.ad, 17, FontStyle.Bold, RenkAcikYazi, TextAnchor.UpperLeft);
            yAd.rectTransform.anchorMin = new Vector2(0f, 1f);
            yAd.rectTransform.anchorMax = new Vector2(0.78f, 1f);
            yAd.rectTransform.pivot = new Vector2(0f, 1f);
            yAd.rectTransform.anchoredPosition = new Vector2(14f, -8f);
            yAd.rectTransform.sizeDelta = new Vector2(0f, 24f);

            Text yKat = YaziOlustur("Kat", satir.transform, y.kategori, 12, FontStyle.Normal, RenkSolukYazi, TextAnchor.UpperLeft);
            yKat.rectTransform.anchorMin = new Vector2(0f, 1f);
            yKat.rectTransform.anchorMax = new Vector2(0.78f, 1f);
            yKat.rectTransform.pivot = new Vector2(0f, 1f);
            yKat.rectTransform.anchoredPosition = new Vector2(14f, -31f);
            yKat.rectTransform.sizeDelta = new Vector2(0f, 18f);

            Text yPuan = YaziOlustur("Puan", satir.transform, y.puan.ToString(), 22, FontStyle.Bold, y.barRengi, TextAnchor.MiddleRight);
            yPuan.rectTransform.anchorMin = new Vector2(0.78f, 1f);
            yPuan.rectTransform.anchorMax = new Vector2(1f, 1f);
            yPuan.rectTransform.pivot = new Vector2(1f, 1f);
            yPuan.rectTransform.anchoredPosition = new Vector2(-14f, -8f);
            yPuan.rectTransform.sizeDelta = new Vector2(0f, 34f);

            GameObject barArka = PanelOlustur("BarArka", satir.transform,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 9f), new Vector2(-28f, 8f), new Color(1f, 1f, 1f, 0.12f));

            GameObject barDoluObj = PanelOlustur("BarDolu", barArka.transform,
                Vector2.zero, Vector2.one, new Vector2(0f, 0.5f),
                Vector2.zero, Vector2.zero, y.barRengi);
            Image barImg = barDoluObj.GetComponent<Image>();
            barImg.sprite = BeyazSpriteOlustur();
            barImg.type = Image.Type.Filled;
            barImg.fillMethod = Image.FillMethod.Horizontal;
            barImg.fillAmount = 0f;

            _yetenekBarDolu.Add(barImg);
            _yetenekHedefOran.Add(Mathf.Clamp01(y.puan / 20f));
        }

        yetenekObj.SetActive(false);

        // Doctor Strange Çoklu Evren Zaman Çizelgesi (1. bölümde aktif)
        _evrenAlani = new GameObject("Evren_Portallari", typeof(RectTransform));
        _evrenAlani.transform.SetParent(contentObj.transform, false);
        VerticalLayoutGroup evVlg = _evrenAlani.AddComponent<VerticalLayoutGroup>();
        evVlg.spacing = 10f;
        evVlg.childControlWidth = true;
        evVlg.childControlHeight = true;
        evVlg.childForceExpandWidth = true;
        evVlg.childForceExpandHeight = false;

        GameObject evSatir = new GameObject("Portal_Butonlari", typeof(RectTransform));
        evSatir.transform.SetParent(_evrenAlani.transform, false);
        LayoutElement evSatirLe = evSatir.AddComponent<LayoutElement>();
        evSatirLe.preferredHeight = 42f;
        HorizontalLayoutGroup evHlg = evSatir.AddComponent<HorizontalLayoutGroup>();
        evHlg.spacing = 8f;
        evHlg.childControlWidth = true;
        evHlg.childControlHeight = true;
        evHlg.childForceExpandWidth = true;
        evHlg.childForceExpandHeight = true;

        _evrenBtnKenar = new Image[evrenPortallari.Count];
        for (int i = 0; i < evrenPortallari.Count; i++)
        {
            EvrenPortali ep = evrenPortallari[i];
            GameObject pBtnObj = PanelOlustur($"Portal_{ep.yil}", evSatir.transform,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(100f, 42f), new Color(0.08f, 0.12f, 0.22f, 0.92f));
            Button pb = pBtnObj.AddComponent<Button>();
            ColorBlock pcb = pb.colors;
            pcb.normalColor = new Color(0.08f, 0.12f, 0.22f, 0.92f);
            pcb.highlightedColor = new Color(0.16f, 0.22f, 0.36f, 1f);
            pcb.pressedColor = ep.portalRengi;
            pb.colors = pcb;

            int capEv = i;
            pb.onClick.AddListener(() => EvrenSec(capEv));

            Image pKenar = PanelOlustur("Kenar", pBtnObj.transform,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
                Vector2.zero, new Vector2(0f, 3f), new Color(ep.portalRengi.r, ep.portalRengi.g, ep.portalRengi.b, 0.35f)).GetComponent<Image>();
            pKenar.raycastTarget = false;
            _evrenBtnKenar[i] = pKenar;

            Text pt = YaziOlustur("Label", pBtnObj.transform, ep.yil, 13, FontStyle.Bold, RenkAcikYazi, TextAnchor.MiddleCenter);
            TamKapla(pt.rectTransform);
        }

        GameObject evKutu = PanelOlustur("Aktif_Evren_Kutu", _evrenAlani.transform,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(0f, 126f), new Color(0.07f, 0.11f, 0.20f, 0.88f));
        LayoutElement evKutuLe = evKutu.AddComponent<LayoutElement>();
        evKutuLe.preferredHeight = 126f;

        _evrenKenar = PanelOlustur("SolKenar", evKutu.transform,
            new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f),
            Vector2.zero, new Vector2(4f, 0f), RenkAltin).GetComponent<Image>();
        _evrenKenar.raycastTarget = false;

        _evrenBaslikText = YaziOlustur("EvrenBaslik", evKutu.transform, "", 16, FontStyle.Bold, RenkAltin, TextAnchor.UpperLeft);
        _evrenBaslikText.rectTransform.anchorMin = new Vector2(0f, 1f);
        _evrenBaslikText.rectTransform.anchorMax = new Vector2(1f, 1f);
        _evrenBaslikText.rectTransform.pivot = new Vector2(0f, 1f);
        _evrenBaslikText.rectTransform.anchoredPosition = new Vector2(16f, -10f);
        _evrenBaslikText.rectTransform.sizeDelta = new Vector2(-32f, 26f);

        _evrenAciklamaText = YaziOlustur("EvrenAciklama", evKutu.transform, "", 14, FontStyle.Normal, RenkAcikYazi, TextAnchor.UpperLeft);
        _evrenAciklamaText.lineSpacing = 1.22f;
        _evrenAciklamaText.horizontalOverflow = HorizontalWrapMode.Wrap;
        _evrenAciklamaText.rectTransform.anchorMin = Vector2.zero;
        _evrenAciklamaText.rectTransform.anchorMax = Vector2.one;
        _evrenAciklamaText.rectTransform.offsetMin = new Vector2(16f, 10f);
        _evrenAciklamaText.rectTransform.offsetMax = new Vector2(-16f, -38f);

        _evrenAlani.SetActive(false);

        // Gövde metni
        _kartIcerik = YaziOlustur("Icerik", contentObj.transform, "", 16, FontStyle.Normal, new Color(0.90f, 0.94f, 0.99f), TextAnchor.UpperLeft);
        _kartIcerik.lineSpacing = 1.28f;
        _kartIcerik.horizontalOverflow = HorizontalWrapMode.Wrap;
        _kartIcerik.verticalOverflow = VerticalWrapMode.Overflow;

        // Tıklanabilir İletişim Butonları (5. bölümde aktif)
        _iletisimAlani = new GameObject("Iletisim_Butonlari", typeof(RectTransform));
        _iletisimAlani.transform.SetParent(contentObj.transform, false);
        LayoutElement ileLe = _iletisimAlani.AddComponent<LayoutElement>();
        ileLe.preferredHeight = 46f;
        HorizontalLayoutGroup ileHlg = _iletisimAlani.AddComponent<HorizontalLayoutGroup>();
        ileHlg.spacing = 10f;
        ileHlg.childControlWidth = true;
        ileHlg.childControlHeight = true;
        ileHlg.childForceExpandWidth = true;
        ileHlg.childForceExpandHeight = true;

        LinkButonuEkle(_iletisimAlani.transform, "E-POSTA", RenkCyan, () => Application.OpenURL($"mailto:{emailAdresi}"));
        LinkButonuEkle(_iletisimAlani.transform, "LINKEDIN", RenkAltin, () => Application.OpenURL(linkedinUrl));
        LinkButonuEkle(_iletisimAlani.transform, "INSTAGRAM", RenkKirmizi, () => Application.OpenURL(instagramUrl));
        _iletisimAlani.SetActive(false);

        // Alt "ÜSSE DÖN" butonu
        GameObject geriBtnObj = PanelOlustur("Btn_GeriDon", kartObj.transform,
            new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 22f), new Vector2(-60f, 48f), RenkKirmizi);
        Button geriBtn = geriBtnObj.AddComponent<Button>();
        ColorBlock gcb = geriBtn.colors;
        gcb.normalColor = new Color(0.76f, 0.12f, 0.16f, 0.95f);
        gcb.highlightedColor = new Color(0.95f, 0.20f, 0.24f, 1f);
        gcb.pressedColor = new Color(0.55f, 0.08f, 0.10f, 1f);
        geriBtn.colors = gcb;
        geriBtn.onClick.AddListener(() =>
        {
            if (KameraOdak.Ornek != null) KameraOdak.Ornek.GeriDon();
        });
        Text gbt = YaziOlustur("Label", geriBtnObj.transform, "<  ÜSSE DÖN   [ESC]", 15, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        TamKapla(gbt.rectTransform);

        // --- ALT MARVEL KARAKTER SEÇİCİ DESTESİ ---
        GameObject heroDeck = new GameObject("Kahraman_Secici", typeof(RectTransform));
        heroDeck.transform.SetParent(canvasObj.transform, false);
        RectTransform deckRt = heroDeck.GetComponent<RectTransform>();
        deckRt.anchorMin = new Vector2(0f, 0f);
        deckRt.anchorMax = new Vector2(0f, 0f);
        deckRt.pivot = new Vector2(0f, 0f);
        deckRt.anchoredPosition = new Vector2(28f, 68f);
        deckRt.sizeDelta = new Vector2(820f, 68f);

        HorizontalLayoutGroup dhlg = heroDeck.AddComponent<HorizontalLayoutGroup>();
        dhlg.spacing = 10f;
        dhlg.childAlignment = TextAnchor.MiddleLeft;
        dhlg.childControlWidth = true;
        dhlg.childControlHeight = true;
        dhlg.childForceExpandWidth = false;
        dhlg.childForceExpandHeight = true;

        _heroKartKenar = new Image[bolumler.Count];
        for (int i = 0; i < bolumler.Count; i++)
        {
            BolumVerisi bv = bolumler[i];
            string heroLabel = string.IsNullOrEmpty(bv.karakterAdi) ? $"KAHRAMAN {i + 1}" : bv.karakterAdi;

            GameObject hBtnObj = PanelOlustur($"Hero_{i}", heroDeck.transform,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(154f, 74f), new Color(0.04f, 0.07f, 0.15f, 0.90f));
            LayoutElement hle = hBtnObj.AddComponent<LayoutElement>();
            hle.preferredWidth = 154f;
            hle.preferredHeight = 74f;

            Button hBtn = hBtnObj.AddComponent<Button>();
            ColorBlock hcb = hBtn.colors;
            hcb.normalColor = new Color(0.04f, 0.07f, 0.15f, 0.90f);
            hcb.highlightedColor = new Color(0.11f, 0.18f, 0.34f, 0.98f);
            hcb.pressedColor = new Color(bv.vurguRengi.r * 0.55f, bv.vurguRengi.g * 0.55f, bv.vurguRengi.b * 0.55f, 1f);
            hBtn.colors = hcb;

            int capIdx = i;
            hBtn.onClick.AddListener(() =>
            {
                if (KameraOdak.Ornek != null) KameraOdak.Ornek.BolumeGit(capIdx);
            });

            Image topBorder = PanelOlustur("Kenar", hBtnObj.transform,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
                Vector2.zero, new Vector2(0f, 4f), new Color(bv.vurguRengi.r, bv.vurguRengi.g, bv.vurguRengi.b, 0.30f)).GetComponent<Image>();
            topBorder.raycastTarget = false;
            _heroKartKenar[i] = topBorder;

            Text hHero = YaziOlustur("Kahraman", hBtnObj.transform, heroLabel, 14, FontStyle.Bold, bv.vurguRengi, TextAnchor.UpperCenter);
            hHero.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            hHero.rectTransform.anchorMax = new Vector2(1f, 1f);
            hHero.rectTransform.offsetMin = new Vector2(6f, 0f);
            hHero.rectTransform.offsetMax = new Vector2(-6f, -10f);

            Text hSub = YaziOlustur("Bolum", hBtnObj.transform, bv.kisaAd, 12, FontStyle.Bold, RenkAcikYazi, TextAnchor.LowerCenter);
            hSub.rectTransform.anchorMin = new Vector2(0f, 0f);
            hSub.rectTransform.anchorMax = new Vector2(1f, 0.55f);
            hSub.rectTransform.offsetMin = new Vector2(6f, 10f);
            hSub.rectTransform.offsetMax = new Vector2(-6f, 0f);
        }

        // --- ALT DURUM ÇUBUĞU ---
        GameObject altBar = PanelOlustur("Alt_Durum_Bar", canvasObj.transform,
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f),
            new Vector2(28f, 16f), new Vector2(680f, 38f), RenkPanelUst);
        altBar.GetComponent<Image>().raycastTarget = false;

        _durumNokta = PanelOlustur("Nokta", altBar.transform,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(18f, 0f), new Vector2(10f, 10f), RenkCyan).GetComponent<Image>();
        _durumNokta.raycastTarget = false;

        _durumYazi = YaziOlustur("Durum", altBar.transform,
            "Bir 3D istasyona tıkla  •  1-5: Hızlı geçiş  •  ESC: Genel görünüm",
            13, FontStyle.Bold, RenkAcikYazi, TextAnchor.MiddleLeft);
        _durumYazi.raycastTarget = false;
        _durumYazi.rectTransform.anchorMin = Vector2.zero;
        _durumYazi.rectTransform.anchorMax = Vector2.one;
        _durumYazi.rectTransform.offsetMin = new Vector2(40f, 0f);
        _durumYazi.rectTransform.offsetMax = new Vector2(-18f, 0f);

        // --- MÜZİK AÇ / KAPAT BUTONU (Sağ Alt) ---
        GameObject muzikBtnObj = PanelOlustur("Btn_Muzik", canvasObj.transform,
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
            new Vector2(-28f, 16f), new Vector2(150f, 38f), new Color(0.06f, 0.10f, 0.20f, 0.92f));
        Button muzikBtn = muzikBtnObj.AddComponent<Button>();
        ColorBlock mcb = muzikBtn.colors;
        mcb.normalColor = new Color(0.06f, 0.10f, 0.20f, 0.92f);
        mcb.highlightedColor = new Color(0.12f, 0.20f, 0.36f, 1f);
        mcb.pressedColor = RenkCyan;
        muzikBtn.colors = mcb;
        _muzikBtnText = YaziOlustur("Label", muzikBtnObj.transform, "♪ MÜZİK: AÇIK", 12, FontStyle.Bold, RenkCyan, TextAnchor.MiddleCenter);
        TamKapla(_muzikBtnText.rectTransform);
        muzikBtn.onClick.AddListener(() =>
        {
            if (MarvelMuzik.Ornek != null)
            {
                MarvelMuzik.Ornek.SesiAcKapat();
                bool sessiz = MarvelMuzik.Ornek.SessizMi;
                _muzikBtnText.text = sessiz ? "♪ MÜZİK: KAPALI" : "♪ MÜZİK: AÇIK";
                _muzikBtnText.color = sessiz ? RenkSolukYazi : RenkCyan;
            }
        });

        // --- KARŞILAMA / GİRİŞ EKRANI ("Merhaba, ben Esmer") ---
        GirisEkraniOlustur(canvasObj.transform);
    }

    void GirisEkraniOlustur(Transform canvasTransform)
    {
        _girisOverlay = PanelOlustur("Giris_Ekrani", canvasTransform,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero, new Color(0.02f, 0.04f, 0.09f, 0.94f));
        _girisGroup = _girisOverlay.AddComponent<CanvasGroup>();
        _girisGroup.alpha = 1f;

        GameObject kart = PanelOlustur("Giris_Kart", _girisOverlay.transform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(680f, 410f), new Color(0.05f, 0.08f, 0.17f, 0.98f));

        PanelOlustur("UstCizgi", kart.transform,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
            Vector2.zero, new Vector2(0f, 5f), RenkKirmizi).GetComponent<Image>().raycastTarget = false;
        PanelOlustur("AltCizgi", kart.transform,
            new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
            Vector2.zero, new Vector2(0f, 4f), RenkCyan).GetComponent<Image>().raycastTarget = false;

        Text rozet = YaziOlustur("Rozet", kart.transform, "S.H.I.E.L.D.  //  STARK LAB 3D CV", 14, FontStyle.Bold, RenkCyan, TextAnchor.MiddleCenter);
        rozet.rectTransform.anchorMin = new Vector2(0f, 1f);
        rozet.rectTransform.anchorMax = new Vector2(1f, 1f);
        rozet.rectTransform.pivot = new Vector2(0.5f, 1f);
        rozet.rectTransform.anchoredPosition = new Vector2(0f, -34f);
        rozet.rectTransform.sizeDelta = new Vector2(-60f, 26f);

        Text baslik = YaziOlustur("Baslik", kart.transform, "Merhaba, ben Esmer!", 46, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        baslik.rectTransform.anchorMin = new Vector2(0f, 1f);
        baslik.rectTransform.anchorMax = new Vector2(1f, 1f);
        baslik.rectTransform.pivot = new Vector2(0.5f, 1f);
        baslik.rectTransform.anchoredPosition = new Vector2(0f, -84f);
        baslik.rectTransform.sizeDelta = new Vector2(-60f, 64f);

        Text alt = YaziOlustur("Alt", kart.transform, "ESMER JABREYILOVA  •  UNITY & BÖTE GELİŞTİRİCİ", 16, FontStyle.Bold, RenkAltin, TextAnchor.MiddleCenter);
        alt.rectTransform.anchorMin = new Vector2(0f, 1f);
        alt.rectTransform.anchorMax = new Vector2(1f, 1f);
        alt.rectTransform.pivot = new Vector2(0.5f, 1f);
        alt.rectTransform.anchoredPosition = new Vector2(0f, -156f);
        alt.rectTransform.sizeDelta = new Vector2(-60f, 28f);

        Text aciklama = YaziOlustur("Aciklama", kart.transform,
            "3D Marvel üssüme hoş geldin! Doktor Strange, Iron Man, Spider-Man,\nCaptain Marvel ve Captain America kartlarıyla eğitimimi, projelerimi\nve yeteneklerimi etkileşimli olarak keşfedebilirsin.",
            16, FontStyle.Normal, RenkSolukYazi, TextAnchor.MiddleCenter);
        aciklama.lineSpacing = 1.32f;
        aciklama.rectTransform.anchorMin = new Vector2(0f, 1f);
        aciklama.rectTransform.anchorMax = new Vector2(1f, 1f);
        aciklama.rectTransform.pivot = new Vector2(0.5f, 1f);
        aciklama.rectTransform.anchoredPosition = new Vector2(0f, -200f);
        aciklama.rectTransform.sizeDelta = new Vector2(-80f, 92f);

        GameObject baslaObj = PanelOlustur("Btn_Basla", kart.transform,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 38f), new Vector2(300f, 54f), RenkKirmizi);
        Button baslaBtn = baslaObj.AddComponent<Button>();
        ColorBlock bcb = baslaBtn.colors;
        bcb.normalColor = new Color(0.84f, 0.14f, 0.18f, 1f);
        bcb.highlightedColor = new Color(0.98f, 0.24f, 0.28f, 1f);
        bcb.pressedColor = RenkAltin;
        baslaBtn.colors = bcb;

        Text bt = YaziOlustur("Label", baslaObj.transform, "ÜSSE GİRİŞ YAP   ▶", 17, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        TamKapla(bt.rectTransform);

        baslaBtn.onClick.AddListener(() =>
        {
            _girisKapandi = true;
            _girisGroup.blocksRaycasts = false;
            _girisGroup.interactable = false;
            if (MarvelMuzik.Ornek != null)
                MarvelMuzik.Ornek.Baslat();
        });
    }

    public void EvrenSec(int idx)
    {
        if (evrenPortallari == null || idx < 0 || idx >= evrenPortallari.Count) return;
        EvrenPortali ep = evrenPortallari[idx];

        if (_evrenBaslikText != null)
        {
            _evrenBaslikText.text = $"{ep.evrenAdi}  —  {ep.baslik}";
            _evrenBaslikText.color = ep.portalRengi;
        }
        if (_evrenAciklamaText != null)
            _evrenAciklamaText.text = ep.aciklama;
        if (_evrenKenar != null)
            _evrenKenar.color = ep.portalRengi;

        if (_evrenBtnKenar != null)
        {
            for (int i = 0; i < _evrenBtnKenar.Length; i++)
            {
                if (_evrenBtnKenar[i] == null) continue;
                Color c = evrenPortallari[i].portalRengi;
                _evrenBtnKenar[i].color = (i == idx) ? c : new Color(c.r, c.g, c.b, 0.25f);
            }
        }
    }

    void LinkButonuEkle(Transform parent, string etiket, Color renk, Action onClick)
    {
        GameObject btnObj = PanelOlustur($"Link_{etiket}", parent,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(140f, 44f), new Color(renk.r * 0.22f, renk.g * 0.22f, renk.b * 0.22f, 0.95f));
        Button b = btnObj.AddComponent<Button>();
        ColorBlock cb = b.colors;
        cb.normalColor = new Color(renk.r * 0.22f, renk.g * 0.22f, renk.b * 0.22f, 0.95f);
        cb.highlightedColor = new Color(renk.r * 0.45f, renk.g * 0.45f, renk.b * 0.45f, 1f);
        cb.pressedColor = renk;
        b.colors = cb;
        b.onClick.AddListener(() => onClick?.Invoke());

        Image border = PanelOlustur("Cizgi", btnObj.transform,
            new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
            Vector2.zero, new Vector2(0f, 3f), renk).GetComponent<Image>();
        border.raycastTarget = false;

        Text t = YaziOlustur("Label", btnObj.transform, etiket, 13, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        TamKapla(t.rectTransform);
    }

    GameObject PanelOlustur(string isim, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size, Color renk)
    {
        GameObject obj = new GameObject(isim, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = obj.GetComponent<Image>();
        img.color = renk;
        return obj;
    }

    Text YaziOlustur(string isim, Transform parent, string metin, int boyut, FontStyle stil, Color renk, TextAnchor hizalama)
    {
        GameObject obj = new GameObject(isim, typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        Text t = obj.GetComponent<Text>();
        t.font = _font;
        t.text = metin;
        t.fontSize = boyut;
        t.fontStyle = stil;
        t.color = renk;
        t.alignment = hizalama;
        t.raycastTarget = false;
        return t;
    }

    void TamKapla(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static Sprite _beyazSprite;
    static Sprite BeyazSpriteOlustur()
    {
        if (_beyazSprite != null) return _beyazSprite;
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        _beyazSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
        return _beyazSprite;
    }
}
