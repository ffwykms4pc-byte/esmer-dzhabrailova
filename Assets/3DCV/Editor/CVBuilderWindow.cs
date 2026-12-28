using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class CVBuilderWindow : EditorWindow
{
    const string MatFolder = "Assets/3DCV/MarvelMaterials";

    static readonly Color ColNavyVoid   = new Color(0.03f, 0.05f, 0.10f);
    static readonly Color ColFloorDark  = new Color(0.06f, 0.09f, 0.16f);
    static readonly Color ColWallDark   = new Color(0.08f, 0.12f, 0.21f);
    static readonly Color ColArmorMid   = new Color(0.13f, 0.18f, 0.29f);
    static readonly Color ColGunmetal   = new Color(0.19f, 0.22f, 0.29f);
    static readonly Color ColCrimson    = new Color(0.78f, 0.11f, 0.15f);
    static readonly Color ColGold       = new Color(0.90f, 0.67f, 0.16f);
    static readonly Color ColCyan       = new Color(0.00f, 0.85f, 1.00f);
    static readonly Color ColEmerald    = new Color(0.16f, 0.88f, 0.58f);
    static readonly Color ColSilver     = new Color(0.80f, 0.85f, 0.92f);

    [MenuItem("Tools/3D CV Studio/Marvel Üssünü Kur")]
    public static void ShowWindow()
    {
        GetWindow<CVBuilderWindow>("Marvel 3D CV");
    }

    void OnGUI()
    {
        GUILayout.Space(8);
        GUILayout.Label("3D CV STUDIO — MARVEL / STARK LAB", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Bu araç sahnedeki eski odayı temizler, Main Camera'daki eksik script uyarılarını kaldırır " +
            "ve 5 etkileşimli istasyonlu (Hakkımda, Eğitim, Deneyim, Yetenekler, Sertifikalar) " +
            "Marvel temalı 3D üssü kurar.",
            MessageType.Info);

        GUILayout.Space(6);
        GUI.backgroundColor = new Color(0.90f, 0.22f, 0.25f);
        if (GUILayout.Button("MARVEL ÜSSÜNÜ KUR", GUILayout.Height(44)))
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Play Modu Açık",
                    "Önce üstteki Play (■) butonuna basıp oyunu durdur, sonra tekrar 'MARVEL ÜSSÜNÜ KUR' butonuna bas.",
                    "Tamam");
                return;
            }
            BuildScene();
        }
        GUI.backgroundColor = Color.white;

        GUILayout.Space(8);
        GUI.backgroundColor = new Color(0.15f, 0.68f, 0.90f);
        if (GUILayout.Button("WEBGL BUILD AL (GitHub Pages / docs)", GUILayout.Height(38)))
        {
            BuildWebGLForGitHub();
        }
        GUI.backgroundColor = Color.white;

        GUILayout.Space(10);
        GUILayout.Label("Kısayollar (Play Modunda):", EditorStyles.miniBoldLabel);
        GUILayout.Label("• 3D objelere tıkla veya üst menüyü kullan\n• 1-5: İstasyonlara uç\n• ESC / 0: Üsse dön", EditorStyles.miniLabel);
    }

    [MenuItem("Tools/3D CV Studio/WebGL Build Al (GitHub Pages)")]
    public static void BuildWebGLForGitHub()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Play Modu Açık", "Önce Play modunu durdur.", "Tamam");
            return;
        }

        EditorSceneManager.SaveOpenScenes();
        string scenePath = EditorSceneManager.GetActiveScene().path;
        if (string.IsNullOrEmpty(scenePath))
            scenePath = "Assets/Scenes/SampleScene.unity";

        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;
        PlayerSettings.runInBackground = true;

        string buildFolder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "docs"));
        if (!Directory.Exists(buildFolder))
            Directory.CreateDirectory(buildFolder);

        BuildPlayerOptions opts = new BuildPlayerOptions
        {
            scenes = new[] { scenePath },
            locationPathName = buildFolder,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(opts);
        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.Log("WebGL Build başarıyla tamamlandı: " + buildFolder);
            EditorUtility.DisplayDialog("WebGL Build Hazır!",
                "Build 'docs' klasörüne başarıyla kaydedildi. Şimdi GitHub'a yükleyebiliriz!",
                "Harika");
        }
        else
        {
            Debug.LogError("WebGL Build başarısız: " + report.summary.result);
        }
    }

    static void EnsureMaterialFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/3DCV"))
            AssetDatabase.CreateFolder("Assets", "3DCV");
        if (!AssetDatabase.IsValidFolder(MatFolder))
            AssetDatabase.CreateFolder("Assets/3DCV", "MarvelMaterials");
    }

    static Material GetOrCreateMat(string name, Color baseColor, float metallic, float smoothness, Color? emission = null, float emissionPower = 0f, bool transparent = false)
    {
        string path = $"{MatFolder}/{name}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        else if (mat.shader != shader)
        {
            mat.shader = shader;
        }

        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", baseColor);
        mat.color = baseColor;
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);

        if (transparent)
        {
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }
        else
        {
            mat.SetFloat("_Surface", 0f);
            mat.SetOverrideTag("RenderType", "Opaque");
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
            mat.SetInt("_ZWrite", 1);
            mat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Geometry;
        }

        if (emission.HasValue && emissionPower > 0f)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission.Value * emissionPower);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        else
        {
            mat.DisableKeyword("_EMISSION");
            if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", Color.black);
        }

        EditorUtility.SetDirty(mat);
        return mat;
    }

    static void BuildScene()
    {
        EnsureMaterialFolder();

        // Eski kökü temizle
        GameObject oldRoot = GameObject.Find("_3DCV_Root");
        if (oldRoot != null) Undo.DestroyObjectImmediate(oldRoot);

        // Materyaller (Assets/3DCV/MarvelMaterials altında kalıcı olarak kaydedilir)
        Material mFloor      = GetOrCreateMat("M_Floor_Obsidian", ColFloorDark, 0.72f, 0.62f);
        Material mWall       = GetOrCreateMat("M_Wall_Titanium", ColWallDark, 0.52f, 0.45f);
        Material mArmor      = GetOrCreateMat("M_Armor_Panel", ColArmorMid, 0.68f, 0.55f);
        Material mGunmetal   = GetOrCreateMat("M_Gunmetal", ColGunmetal, 0.85f, 0.68f);
        Material mCrimson    = GetOrCreateMat("M_Stark_Crimson", ColCrimson, 0.65f, 0.74f, ColCrimson, 0.18f);
        Material mCrimsonGlow= GetOrCreateMat("M_Glow_Crimson", ColCrimson, 0.20f, 0.50f, ColCrimson, 2.2f);
        Material mGold       = GetOrCreateMat("M_Stark_Gold", ColGold, 0.88f, 0.78f, ColGold, 0.22f);
        Material mGoldGlow   = GetOrCreateMat("M_Glow_Gold", ColGold, 0.30f, 0.60f, ColGold, 2.1f);
        Material mCyanGlow   = GetOrCreateMat("M_Glow_Cyan", ColCyan, 0.10f, 0.80f, ColCyan, 2.6f);
        Material mEmeraldGlow= GetOrCreateMat("M_Glow_Emerald", ColEmerald, 0.10f, 0.80f, ColEmerald, 2.2f);
        Material mSilver     = GetOrCreateMat("M_Silver", ColSilver, 0.90f, 0.80f);
        Material mShieldBlue = GetOrCreateMat("M_Shield_Blue", new Color(0.08f, 0.24f, 0.58f), 0.78f, 0.72f);
        Material mHoloCyan   = GetOrCreateMat("M_Holo_Cyan", new Color(0.0f, 0.78f, 1.0f, 0.26f), 0f, 0.9f, ColCyan, 1.4f, true);
        Material mHoloGold   = GetOrCreateMat("M_Holo_Gold", new Color(1.0f, 0.72f, 0.16f, 0.24f), 0f, 0.9f, ColGold, 1.2f, true);
        Material mHoloRed    = GetOrCreateMat("M_Holo_Red", new Color(0.95f, 0.16f, 0.22f, 0.22f), 0f, 0.9f, ColCrimson, 1.2f, true);
        Material mSkin       = GetOrCreateMat("M_Hero_Skin", new Color(0.96f, 0.83f, 0.72f), 0.05f, 0.35f);
        Material mHair       = GetOrCreateMat("M_Hero_Hair", new Color(0.24f, 0.14f, 0.10f), 0.08f, 0.40f);
        Material mBlanket    = GetOrCreateMat("M_Pod_Pad", new Color(0.16f, 0.22f, 0.34f), 0.25f, 0.40f);

        GameObject root = new GameObject("_3DCV_Root");
        Undo.RegisterCreatedObjectUndo(root, "Create Marvel 3D CV HQ");

        // --- KAMERA ---
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            camObj.transform.SetParent(root.transform);
            cam = camObj.AddComponent<Camera>();
            camObj.AddComponent<AudioListener>();
        }

        // Eski silinmiş scriptleri (Missing Script) temizle
        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(cam.gameObject);

        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = ColNavyVoid;
        cam.orthographic = false;
        cam.fieldOfView = 36f;
        cam.transform.position = new Vector3(8.2f, 6.2f, -8.2f);
        cam.transform.LookAt(new Vector3(-0.15f, 1.35f, 0.25f));

        UniversalAdditionalCameraData uacd = cam.GetComponent<UniversalAdditionalCameraData>();
        if (uacd != null) uacd.renderPostProcessing = true;

        KameraOdak odak = cam.GetComponent<KameraOdak>();
        if (odak == null) odak = cam.gameObject.AddComponent<KameraOdak>();
        odak.gecisHizi = 4.5f;
        odak.paralaksGucu = 0.32f;

        // Atmosfer & ortam ışığı
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.16f, 0.22f, 0.34f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = ColNavyVoid;
        RenderSettings.fogStartDistance = 18f;
        RenderSettings.fogEndDistance = 36f;

        // --- ANA IŞIK ---
        Light dirLight = FindFirstObjectByType<Light>();
        if (dirLight == null || dirLight.type != LightType.Directional)
        {
            GameObject lightObj = new GameObject("Directional Light");
            lightObj.transform.SetParent(root.transform);
            dirLight = lightObj.AddComponent<Light>();
            dirLight.type = LightType.Directional;
        }
        dirLight.transform.rotation = Quaternion.Euler(46f, -38f, 0f);
        dirLight.color = new Color(0.80f, 0.90f, 1.0f);
        dirLight.intensity = 0.95f;
        dirLight.shadows = LightShadows.Soft;

        // --- ODA DİORAMA ---
        GameObject room = new GameObject("StarkLab_Diorama");
        room.transform.SetParent(root.transform);

        // Zemin ve Duvarlar
        CreateBox("Floor_Base", room.transform, new Vector3(0f, -0.18f, 0f), new Vector3(7.2f, 0.36f, 7.2f), mFloor);
        CreateBox("Floor_Border_Front", room.transform, new Vector3(0f, -0.02f, -3.58f), new Vector3(7.24f, 0.08f, 0.06f), mCyanGlow, false);
        CreateBox("Floor_Border_Right", room.transform, new Vector3(3.58f, -0.02f, 0f), new Vector3(0.06f, 0.08f, 7.24f), mCyanGlow, false);

        // Zemin LED ızgara çizgileri
        for (float g = -2.4f; g <= 2.41f; g += 1.2f)
        {
            CreateBox($"GridX_{g:F1}", room.transform, new Vector3(g, 0.004f, 0f), new Vector3(0.022f, 0.008f, 6.9f), mHoloCyan, false);
            CreateBox($"GridZ_{g:F1}", room.transform, new Vector3(0f, 0.004f, g), new Vector3(6.9f, 0.008f, 0.022f), mHoloCyan, false);
        }

        // Duvarlar
        CreateBox("Wall_Left", room.transform, new Vector3(-3.45f, 2.05f, 0f), new Vector3(0.3f, 4.1f, 7.2f), mWall);
        CreateBox("Wall_Back", room.transform, new Vector3(0f, 2.05f, 3.45f), new Vector3(7.2f, 4.1f, 0.3f), mWall);

        // Duvar zırh kaburgaları
        for (float rz = -2.6f; rz <= 2.61f; rz += 1.73f)
            CreateBox($"Rib_Left_{rz:F1}", room.transform, new Vector3(-3.27f, 2.05f, rz), new Vector3(0.08f, 3.9f, 0.16f), mArmor);
        for (float rx = -2.6f; rx <= 2.61f; rx += 1.73f)
            CreateBox($"Rib_Back_{rx:F1}", room.transform, new Vector3(rx, 2.05f, 3.27f), new Vector3(0.16f, 3.9f, 0.08f), mArmor);

        // Stark Kırmızı & Altın Üst/Alt Şeritler + Cyan LED
        CreateBox("Trim_Left_Top_Gold", room.transform, new Vector3(-3.24f, 3.88f, 0f), new Vector3(0.10f, 0.12f, 7.1f), mGold);
        CreateBox("Trim_Back_Top_Gold", room.transform, new Vector3(0f, 3.88f, 3.24f), new Vector3(7.1f, 0.12f, 0.10f), mGold);
        CreateBox("Trim_Left_Red", room.transform, new Vector3(-3.25f, 3.68f, 0f), new Vector3(0.08f, 0.18f, 7.1f), mCrimson);
        CreateBox("Trim_Back_Red", room.transform, new Vector3(0f, 3.68f, 3.25f), new Vector3(7.1f, 0.18f, 0.08f), mCrimson);
        CreateBox("LED_Left_Bot", room.transform, new Vector3(-3.26f, 0.08f, 0f), new Vector3(0.05f, 0.05f, 6.95f), mCyanGlow, false);
        CreateBox("LED_Back_Bot", room.transform, new Vector3(0f, 0.08f, 3.26f), new Vector3(6.95f, 0.05f, 0.05f), mCyanGlow, false);
        CreateBox("LED_Left_Top", room.transform, new Vector3(-3.26f, 3.55f, 0f), new Vector3(0.04f, 0.04f, 6.95f), mCyanGlow, false);
        CreateBox("LED_Back_Top", room.transform, new Vector3(0f, 3.55f, 3.26f), new Vector3(6.95f, 0.04f, 0.04f), mCyanGlow, false);

        // --- AVENGERS STİLİ GEOMETRİK 'A' AMBLEMİ (Arka Duvar Üst) ---
        GameObject avengersEmblem = new GameObject("Avengers_Emblem");
        avengersEmblem.transform.SetParent(room.transform);
        avengersEmblem.transform.localPosition = new Vector3(0.35f, 3.35f, 3.16f);
        CreateCylinder("A_Ring", avengersEmblem.transform, Vector3.zero, new Vector3(0.92f, 0.03f, 0.92f), Quaternion.Euler(90f, 0f, 0f), mGunmetal, false);
        CreateCylinder("A_RingGlow", avengersEmblem.transform, new Vector3(0f, 0f, -0.02f), new Vector3(0.84f, 0.015f, 0.84f), Quaternion.Euler(90f, 0f, 0f), mCyanGlow, false);
        CreateCylinder("A_RingInner", avengersEmblem.transform, new Vector3(0f, 0f, -0.035f), new Vector3(0.74f, 0.02f, 0.74f), Quaternion.Euler(90f, 0f, 0f), mWall, false);
        CreateBox("A_LeftLeg", avengersEmblem.transform, new Vector3(-0.08f, -0.02f, -0.05f), new Vector3(0.11f, 0.76f, 0.05f), mGoldGlow, false).transform.localRotation = Quaternion.Euler(0f, 0f, -20f);
        CreateBox("A_RightLeg", avengersEmblem.transform, new Vector3(0.13f, -0.02f, -0.05f), new Vector3(0.11f, 0.76f, 0.05f), mGoldGlow, false).transform.localRotation = Quaternion.Euler(0f, 0f, 8f);
        CreateBox("A_Cross", avengersEmblem.transform, new Vector3(0.03f, -0.08f, -0.06f), new Vector3(0.46f, 0.09f, 0.05f), mCrimsonGlow, false);

        // --- 1. HAKKIMDA: Sol Duvar Doctor Strange Çoklu Evren Portalı ---
        GameObject aboutGroup = new GameObject("Btn_HologramWall");
        aboutGroup.transform.SetParent(room.transform);
        aboutGroup.transform.localPosition = new Vector3(-3.16f, 2.08f, -0.05f);
        BoxCollider aboutCol = aboutGroup.AddComponent<BoxCollider>();
        aboutCol.size = new Vector3(0.32f, 1.65f, 2.45f);

        CreateBox("Holo_BackFrame", aboutGroup.transform, Vector3.zero, new Vector3(0.10f, 1.56f, 2.40f), mGunmetal, false);
        CreateBox("Holo_GoldBarT", aboutGroup.transform, new Vector3(0.05f, 0.76f, 0f), new Vector3(0.05f, 0.08f, 2.38f), mGoldGlow, false);
        CreateBox("Holo_EmeraldBarB", aboutGroup.transform, new Vector3(0.05f, -0.76f, 0f), new Vector3(0.05f, 0.06f, 2.38f), mEmeraldGlow, false);
        GameObject holoScreen = CreateBox("Holo_Screen", aboutGroup.transform, new Vector3(0.10f, 0f, 0f), new Vector3(0.03f, 1.32f, 2.16f), mHoloGold, false);
        holoScreen.AddComponent<HoloAnimasyon>().suzulmeYuksekligi = 0.03f;

        // 3D Büyük Ekranda Doctor Strange Kart Görselini Göster (Quad ile düzgün UV)
        Texture2D card1Tex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/3DCV/MarvelCards/Card_01_IronMan_Hakkimda.png");
        if (card1Tex != null)
        {
            Material mScreenCard = GetOrCreateMat("M_Screen_DoctorStrange", Color.white, 0.05f, 0.45f, Color.white, 0.35f);
            mScreenCard.mainTexture = card1Tex;
            if (mScreenCard.HasProperty("_BaseMap")) mScreenCard.SetTexture("_BaseMap", card1Tex);
            if (mScreenCard.HasProperty("_EmissionMap")) mScreenCard.SetTexture("_EmissionMap", card1Tex);
            EditorUtility.SetDirty(mScreenCard);

            GameObject screenQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            screenQuad.name = "Holo_Card_Display";
            screenQuad.transform.SetParent(holoScreen.transform, false);
            screenQuad.transform.localPosition = new Vector3(0.55f, 0f, 0.16f);
            screenQuad.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
            screenQuad.transform.localScale = new Vector3(0.46f, 0.94f, 1f);
            screenQuad.GetComponent<Renderer>().sharedMaterial = mScreenCard;
            DestroyImmediate(screenQuad.GetComponent<Collider>());
        }

        // Doctor Strange Dönen Mistik Portal Halkası + Agamotto Gözü (kartın solunda, yazıları kapatmaz)
        GameObject mysticPortal = new GameObject("Mystic_Multiverse_Portal");
        mysticPortal.transform.SetParent(aboutGroup.transform, false);
        mysticPortal.transform.localPosition = new Vector3(0.14f, 0f, -0.78f);
        mysticPortal.AddComponent<HoloAnimasyon>().donusHizi = new Vector3(26f, 0f, 0f);
        for (int p = 0; p < 12; p++)
        {
            float ang = p * 30f * Mathf.Deg2Rad;
            Vector3 rp = new Vector3(0f, Mathf.Sin(ang) * 0.26f, Mathf.Cos(ang) * 0.26f);
            GameObject rune = CreateBox($"PortalRune_{p}", mysticPortal.transform, rp, new Vector3(0.025f, 0.05f, 0.05f), p % 2 == 0 ? mGoldGlow : mEmeraldGlow, false);
            rune.transform.localRotation = Quaternion.Euler(p * 30f, 0f, 0f);
        }
        CreateCylinder("Agamotto_Eye", aboutGroup.transform, new Vector3(0.15f, 0f, -0.78f), new Vector3(0.16f, 0.02f, 0.16f), Quaternion.Euler(0f, 0f, 90f), mEmeraldGlow, false);

        Transform camHakkimda = CreateCamPoint("Kamera_Hakkimda", room.transform, new Vector3(0.55f, 1.98f, 0.85f), new Vector3(-3.16f, 2.04f, 0.82f));
        AttachInteraction(aboutGroup, camHakkimda, 0, "HAKKIMDA", "Dr. Strange • Çoklu Evren Zaman Çizelgesi", ColGold);
        CreateBillboardLabel("Label_Hakkimda", room.transform, new Vector3(-2.90f, 3.16f, -0.05f), "HAKKIMDA", "01 • DR. STRANGE", ColGold);

        // --- 2. EĞİTİM: Merkez Arc Reactor Platformu ---
        GameObject reactorGroup = new GameObject("Btn_ArcReactor");
        reactorGroup.transform.SetParent(room.transform);
        reactorGroup.transform.localPosition = new Vector3(-0.15f, 0.04f, -0.60f);
        BoxCollider reactorCol = reactorGroup.AddComponent<BoxCollider>();
        reactorCol.size = new Vector3(2.55f, 0.35f, 2.55f);

        CreateCylinder("Reactor_Base", reactorGroup.transform, new Vector3(0f, 0.00f, 0f), new Vector3(2.45f, 0.05f, 2.45f), Quaternion.identity, mGunmetal, false);
        CreateCylinder("Reactor_GoldRing", reactorGroup.transform, new Vector3(0f, 0.055f, 0f), new Vector3(2.12f, 0.03f, 2.12f), Quaternion.identity, mGold, false);
        CreateCylinder("Reactor_DarkPit", reactorGroup.transform, new Vector3(0f, 0.07f, 0f), new Vector3(1.88f, 0.03f, 1.88f), Quaternion.identity, mFloor, false);

        GameObject ringOuter = new GameObject("Reactor_SpinRing_Outer");
        ringOuter.transform.SetParent(reactorGroup.transform, false);
        ringOuter.transform.localPosition = new Vector3(0f, 0.11f, 0f);
        ringOuter.AddComponent<HoloAnimasyon>().donusHizi = new Vector3(0f, 28f, 0f);
        for (int s = 0; s < 10; s++)
        {
            float ang = s * 36f * Mathf.Deg2Rad;
            Vector3 sp = new Vector3(Mathf.Cos(ang) * 0.78f, 0f, Mathf.Sin(ang) * 0.78f);
            GameObject seg = CreateBox($"Coil_{s}", ringOuter.transform, sp, new Vector3(0.22f, 0.04f, 0.14f), mCyanGlow, false);
            seg.transform.localRotation = Quaternion.Euler(0f, -s * 36f, 0f);
        }

        GameObject core = CreateCylinder("Reactor_Core", reactorGroup.transform, new Vector3(0f, 0.12f, 0f), new Vector3(0.95f, 0.045f, 0.95f), Quaternion.identity, mCyanGlow, false);
        HoloAnimasyon coreAnim = core.AddComponent<HoloAnimasyon>();
        coreAnim.olcekNabiz = 0.06f;
        coreAnim.olcekHizi = 2.6f;

        GameObject holoRing = CreateCylinder("Reactor_HoloDome", reactorGroup.transform, new Vector3(0f, 0.42f, 0f), new Vector3(1.55f, 0.015f, 1.55f), Quaternion.identity, mHoloCyan, false);
        HoloAnimasyon hrAnim = holoRing.AddComponent<HoloAnimasyon>();
        hrAnim.suzulmeYuksekligi = 0.08f;
        hrAnim.suzulmeHizi = 1.4f;
        hrAnim.donusHizi = new Vector3(0f, -18f, 0f);

        GameObject reactorLightObj = new GameObject("ArcReactor_Light");
        reactorLightObj.transform.SetParent(reactorGroup.transform, false);
        reactorLightObj.transform.localPosition = new Vector3(0f, 0.85f, 0f);
        Light rLight = reactorLightObj.AddComponent<Light>();
        rLight.type = LightType.Point;
        rLight.color = ColCyan;
        rLight.intensity = 3.2f;
        rLight.range = 6.5f;
        HoloAnimasyon rlAnim = reactorLightObj.AddComponent<HoloAnimasyon>();
        rlAnim.isikNabzi = true;
        rlAnim.minYogunluk = 2.4f;
        rlAnim.maxYogunluk = 3.8f;

        Transform camEgitim = CreateCamPoint("Kamera_Egitim", room.transform, new Vector3(-0.15f, 4.15f, -2.95f), new Vector3(0.75f, 0.05f, -0.55f));
        AttachInteraction(reactorGroup, camEgitim, 1, "EĞİTİM", "Iron Man • Uludağ Üni. BÖTE", ColCyan);
        CreateBillboardLabel("Label_Egitim", room.transform, new Vector3(-0.15f, 1.15f, -0.60f), "EĞİTİM", "02 • IRON MAN", ColCyan);

        // --- STASIS / DİNLENME KAPSÜLÜ (Yatak - Sol Arka) ---
        CreateBox("Pod_Base", room.transform, new Vector3(-1.95f, 0.24f, 1.95f), new Vector3(2.15f, 0.48f, 1.32f), mGunmetal);
        CreateBox("Pod_Edge_Glow", room.transform, new Vector3(-1.95f, 0.49f, 1.28f), new Vector3(2.12f, 0.04f, 0.04f), mCyanGlow, false);
        CreateBox("Pod_Pad", room.transform, new Vector3(-1.95f, 0.52f, 1.95f), new Vector3(1.98f, 0.12f, 1.18f), mBlanket);
        CreateBox("Pod_Blanket", room.transform, new Vector3(-2.18f, 0.59f, 1.95f), new Vector3(1.42f, 0.08f, 1.16f), mCrimson);
        CreateBox("Pod_Pillow", room.transform, new Vector3(-1.14f, 0.62f, 1.95f), new Vector3(0.36f, 0.16f, 0.88f), mSilver);

        // --- 3. DENEYİM & PROJELER: Stark Komuta Masası ---
        CreateBox("Desk_Top", room.transform, new Vector3(1.88f, 0.92f, 2.02f), new Vector3(2.40f, 0.12f, 1.12f), mArmor);
        CreateBox("Desk_Strip_Front", room.transform, new Vector3(1.88f, 0.92f, 1.45f), new Vector3(2.38f, 0.04f, 0.04f), mCrimsonGlow, false);
        CreateBox("Desk_LegL", room.transform, new Vector3(0.84f, 0.45f, 2.02f), new Vector3(0.16f, 0.90f, 0.96f), mGunmetal);
        CreateBox("Desk_LegR", room.transform, new Vector3(2.92f, 0.45f, 2.02f), new Vector3(0.16f, 0.90f, 0.96f), mGunmetal);
        CreateBox("PC_Tower", room.transform, new Vector3(3.16f, 0.42f, 2.15f), new Vector3(0.34f, 0.82f, 0.64f), mGunmetal);
        CreateBox("PC_LED", room.transform, new Vector3(3.16f, 0.42f, 1.82f), new Vector3(0.05f, 0.66f, 0.03f), mCyanGlow, false);

        CreateBox("Keyboard", room.transform, new Vector3(1.75f, 1.00f, 1.72f), new Vector3(0.68f, 0.04f, 0.24f), mGunmetal);
        CreateBox("Keyboard_RGB", room.transform, new Vector3(1.75f, 1.022f, 1.72f), new Vector3(0.60f, 0.008f, 0.16f), mHoloCyan, false);
        CreateBox("Mouse", room.transform, new Vector3(2.26f, 1.00f, 1.72f), new Vector3(0.12f, 0.04f, 0.18f), mCrimson);

        // Masa Lambası (Altın Işık)
        CreateBox("Lamp_Base", room.transform, new Vector3(0.95f, 1.00f, 2.22f), new Vector3(0.18f, 0.05f, 0.18f), mGold);
        CreateBox("Lamp_Pole", room.transform, new Vector3(0.95f, 1.28f, 2.22f), new Vector3(0.05f, 0.52f, 0.05f), mGunmetal);
        CreateBox("Lamp_Bulb", room.transform, new Vector3(0.95f, 1.54f, 2.22f), new Vector3(0.22f, 0.10f, 0.22f), mGoldGlow, false);
        GameObject deskLightObj = new GameObject("Desk_Gold_Light");
        deskLightObj.transform.SetParent(room.transform, false);
        deskLightObj.transform.localPosition = new Vector3(1.15f, 1.65f, 1.85f);
        Light dLight = deskLightObj.AddComponent<Light>();
        dLight.type = LightType.Point;
        dLight.color = new Color(1.0f, 0.78f, 0.42f);
        dLight.intensity = 2.4f;
        dLight.range = 5.2f;

        // Komuta Sandalyesi
        CreateBox("Chair_Base", room.transform, new Vector3(1.78f, 0.06f, 0.90f), new Vector3(0.58f, 0.08f, 0.58f), mGunmetal);
        CreateBox("Chair_Pole", room.transform, new Vector3(1.78f, 0.30f, 0.90f), new Vector3(0.12f, 0.46f, 0.12f), mGold);
        CreateBox("Chair_Seat", room.transform, new Vector3(1.78f, 0.56f, 0.90f), new Vector3(0.70f, 0.14f, 0.68f), mArmor);
        CreateBox("Chair_Back", room.transform, new Vector3(1.78f, 1.04f, 0.58f), new Vector3(0.66f, 0.92f, 0.14f), mCrimson);
        CreateBox("Chair_Stripe", room.transform, new Vector3(1.78f, 1.04f, 0.655f), new Vector3(0.18f, 0.70f, 0.02f), mGoldGlow, false);

        // Tıklanabilir Çift Hologram Monitör Grubu
        GameObject deskGroup = new GameObject("Btn_CommandDesk");
        deskGroup.transform.SetParent(room.transform);
        deskGroup.transform.localPosition = new Vector3(1.85f, 1.44f, 2.28f);
        BoxCollider deskCol = deskGroup.AddComponent<BoxCollider>();
        deskCol.size = new Vector3(1.95f, 0.80f, 0.55f);

        CreateBox("Monitor_Frame_Main", deskGroup.transform, new Vector3(-0.08f, 0f, 0f), new Vector3(1.12f, 0.64f, 0.07f), mGunmetal, false);
        CreateBox("Monitor_Holo_Main", deskGroup.transform, new Vector3(-0.08f, 0f, -0.05f), new Vector3(1.02f, 0.54f, 0.02f), mHoloCyan, false);
        GameObject sideMon = CreateBox("Monitor_Side_R", deskGroup.transform, new Vector3(0.76f, 0.02f, -0.14f), new Vector3(0.56f, 0.44f, 0.02f), mHoloRed, false);
        sideMon.transform.localRotation = Quaternion.Euler(0f, 26f, 0f);
        CreateBox("Monitor_Stand", deskGroup.transform, new Vector3(-0.08f, -0.40f, 0f), new Vector3(0.14f, 0.24f, 0.10f), mGold, false);

        Transform camDeneyim = CreateCamPoint("Kamera_Deneyim", room.transform, new Vector3(2.25f, 1.72f, -0.35f), new Vector3(2.45f, 1.38f, 2.28f));
        AttachInteraction(deskGroup, camDeneyim, 2, "DENEYİM & PROJELER", "EduEscape • Magic Island • Unity", ColCrimson);
        CreateBillboardLabel("Label_Deneyim", room.transform, new Vector3(1.85f, 2.04f, 2.15f), "DENEYİM", "03 • GÖREV ARŞİVİ", ColCrimson);

        // --- 4. YETENEKLER: Arka Duvar Sağ 6-Bar Güç Matrisi ---
        GameObject skillsGroup = new GameObject("Btn_SkillsMatrix");
        skillsGroup.transform.SetParent(room.transform);
        skillsGroup.transform.localPosition = new Vector3(1.92f, 2.75f, 3.16f);
        BoxCollider skillsCol = skillsGroup.AddComponent<BoxCollider>();
        skillsCol.size = new Vector3(1.90f, 1.15f, 0.25f);

        CreateBox("Skills_Frame", skillsGroup.transform, Vector3.zero, new Vector3(1.86f, 1.08f, 0.08f), mGunmetal, false);
        CreateBox("Skills_Back", skillsGroup.transform, new Vector3(0f, 0f, -0.045f), new Vector3(1.74f, 0.96f, 0.02f), mFloor, false);
        CreateBox("Skills_TopTrim", skillsGroup.transform, new Vector3(0f, 0.52f, -0.06f), new Vector3(1.82f, 0.05f, 0.04f), mGoldGlow, false);

        int[] puanlar = { 20, 20, 19, 19, 18, 17 };
        Material[] barMats = { mCyanGlow, mEmeraldGlow, mGoldGlow, mCyanGlow, mCrimsonGlow, mGoldGlow };
        for (int i = 0; i < puanlar.Length; i++)
        {
            float bx = -0.65f + i * 0.26f;
            float bh = (puanlar[i] / 20f) * 0.72f;
            GameObject bar = CreateBox($"SkillBar_{i}", skillsGroup.transform, new Vector3(bx, -0.40f + bh * 0.5f, -0.08f), new Vector3(0.16f, bh, 0.04f), barMats[i], false);
            HoloAnimasyon ba = bar.AddComponent<HoloAnimasyon>();
            ba.olcekNabiz = 0.03f;
            ba.olcekHizi = 1.8f + i * 0.25f;
        }

        Transform camYetenek = CreateCamPoint("Kamera_Yetenekler", room.transform, new Vector3(2.35f, 2.72f, 0.25f), new Vector3(2.58f, 2.72f, 3.16f));
        AttachInteraction(skillsGroup, camYetenek, 3, "YETENEKLER", "FM 1-20 Güç Matrisi", ColCyan);
        CreateBillboardLabel("Label_Yetenekler", room.transform, new Vector3(1.92f, 3.55f, 3.05f), "YETENEKLER", "04 • GÜÇ MATRİSİ", ColCyan);

        // --- 5. SERTİFİKALAR & ÖDÜLLER: Şeref Rafı + Kupalar ---
        CreateBox("Trophy_Shelf", room.transform, new Vector3(-1.05f, 2.02f, 3.04f), new Vector3(1.92f, 0.10f, 0.46f), mArmor);
        CreateBox("Trophy_LED", room.transform, new Vector3(-1.05f, 1.96f, 2.82f), new Vector3(1.88f, 0.03f, 0.03f), mGoldGlow, false);

        GameObject trophyGroup = new GameObject("Btn_TrophyVault");
        trophyGroup.transform.SetParent(room.transform);
        trophyGroup.transform.localPosition = new Vector3(-1.05f, 2.38f, 3.04f);
        BoxCollider tc = trophyGroup.AddComponent<BoxCollider>();
        tc.size = new Vector3(1.82f, 0.78f, 0.48f);

        CreateBox("Pedestal_1", trophyGroup.transform, new Vector3(-0.56f, -0.26f, 0f), new Vector3(0.28f, 0.10f, 0.28f), mGunmetal, false);
        CreateBox("Trophy_1", trophyGroup.transform, new Vector3(-0.56f, 0.02f, 0f), new Vector3(0.18f, 0.42f, 0.18f), mGold, false);
        CreateBox("Pedestal_2", trophyGroup.transform, new Vector3(0f, -0.26f, 0f), new Vector3(0.34f, 0.12f, 0.34f), mGunmetal, false);
        GameObject mainTrophy = CreateBox("Trophy_2", trophyGroup.transform, new Vector3(0f, 0.12f, 0f), new Vector3(0.24f, 0.60f, 0.24f), mGoldGlow, false);
        mainTrophy.AddComponent<HoloAnimasyon>().donusHizi = new Vector3(0f, 24f, 0f);
        CreateBox("Pedestal_3", trophyGroup.transform, new Vector3(0.56f, -0.26f, 0f), new Vector3(0.28f, 0.10f, 0.28f), mGunmetal, false);
        CreateBox("Trophy_3", trophyGroup.transform, new Vector3(0.56f, 0.02f, 0f), new Vector3(0.18f, 0.42f, 0.18f), mCrimsonGlow, false);

        GameObject rimLightObj = new GameObject("Vault_Crimson_Light");
        rimLightObj.transform.SetParent(room.transform, false);
        rimLightObj.transform.localPosition = new Vector3(-1.05f, 2.75f, 2.55f);
        Light rimLight = rimLightObj.AddComponent<Light>();
        rimLight.type = LightType.Point;
        rimLight.color = new Color(1.0f, 0.28f, 0.32f);
        rimLight.intensity = 2.0f;
        rimLight.range = 4.6f;

        Transform camSertifika = CreateCamPoint("Kamera_Sertifika", room.transform, new Vector3(-0.70f, 2.38f, 0.45f), new Vector3(-0.35f, 2.35f, 3.04f));
        AttachInteraction(trophyGroup, camSertifika, 4, "SERTİFİKALAR", "Startech'25 • Şeref Salonu", ColGold);
        CreateBillboardLabel("Label_Sertifikalar", room.transform, new Vector3(-1.05f, 3.12f, 2.95f), "SERTİFİKALAR", "05 • ŞEREF SALONU", ColGold);

        // --- DEKOR: Vibranium İlhamlı Kalkan (Sol Duvar Ön) ---
        GameObject shield = new GameObject("Vibranium_Shield");
        shield.transform.SetParent(room.transform);
        shield.transform.localPosition = new Vector3(-3.21f, 2.15f, -2.25f);
        shield.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        CreateCylinder("Shield_RedOuter", shield.transform, Vector3.zero, new Vector3(0.96f, 0.03f, 0.96f), Quaternion.Euler(90f, 0f, 0f), mCrimson, false);
        CreateCylinder("Shield_Silver", shield.transform, new Vector3(0f, 0f, 0.015f), new Vector3(0.74f, 0.03f, 0.74f), Quaternion.Euler(90f, 0f, 0f), mSilver, false);
        CreateCylinder("Shield_RedInner", shield.transform, new Vector3(0f, 0f, 0.030f), new Vector3(0.54f, 0.03f, 0.54f), Quaternion.Euler(90f, 0f, 0f), mCrimson, false);
        CreateCylinder("Shield_BlueCenter", shield.transform, new Vector3(0f, 0f, 0.045f), new Vector3(0.34f, 0.03f, 0.34f), Quaternion.Euler(90f, 0f, 0f), mShieldBlue, false);
        CreateBox("Shield_Star1", shield.transform, new Vector3(0f, 0f, 0.068f), new Vector3(0.16f, 0.16f, 0.02f), mSilver, false).transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        CreateBox("Shield_Star2", shield.transform, new Vector3(0f, 0f, 0.070f), new Vector3(0.16f, 0.16f, 0.02f), mSilver, false);

        // --- DEKOR: Fütüristik Holo-Bonsai Saksısı (Sol Ön Köşe) ---
        CreateCylinder("Bonsai_Pot", room.transform, new Vector3(-2.65f, 0.28f, -2.55f), new Vector3(0.58f, 0.28f, 0.58f), Quaternion.identity, mGunmetal);
        CreateCylinder("Bonsai_Ring", room.transform, new Vector3(-2.65f, 0.57f, -2.55f), new Vector3(0.62f, 0.02f, 0.62f), Quaternion.identity, mCyanGlow, false);
        CreateBox("Bonsai_Stem", room.transform, new Vector3(-2.65f, 0.80f, -2.55f), new Vector3(0.10f, 0.45f, 0.10f), mGold, false);
        GameObject holoLeaves = CreateBox("Bonsai_HoloLeaves", room.transform, new Vector3(-2.65f, 1.18f, -2.55f), new Vector3(0.52f, 0.42f, 0.52f), mHoloCyan, false);
        holoLeaves.transform.localRotation = Quaternion.Euler(12f, 35f, 8f);
        HoloAnimasyon blAnim = holoLeaves.AddComponent<HoloAnimasyon>();
        blAnim.donusHizi = new Vector3(0f, 18f, 0f);
        blAnim.suzulmeYuksekligi = 0.04f;

        // --- OTURMA NOKTASI ---
        GameObject oturmaNoktasi = new GameObject("Oturma_Noktasi");
        oturmaNoktasi.transform.SetParent(room.transform);
        oturmaNoktasi.transform.position = new Vector3(1.78f, 1.05f, 0.90f);
        oturmaNoktasi.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

        // --- KAHRAMAN KARAKTER (Stark Teknoloji Zırhı + Göğüs Arc Reactor) ---
        GameObject charObj = new GameObject("Character_Hero");
        charObj.transform.SetParent(root.transform);
        charObj.transform.position = new Vector3(-1.75f, 0.78f, 1.95f);
        charObj.transform.rotation = Quaternion.LookRotation(Vector3.up, Vector3.right);

        CreateBox("Torso_Suit", charObj.transform, Vector3.zero, new Vector3(0.40f, 0.58f, 0.30f), mCrimson, false);
        CreateBox("Shoulder_GoldL", charObj.transform, new Vector3(-0.22f, 0.24f, 0f), new Vector3(0.14f, 0.12f, 0.30f), mGold, false);
        CreateBox("Shoulder_GoldR", charObj.transform, new Vector3(0.22f, 0.24f, 0f), new Vector3(0.14f, 0.12f, 0.30f), mGold, false);
        CreateCylinder("Chest_ArcReactor", charObj.transform, new Vector3(0f, 0.10f, 0.16f), new Vector3(0.13f, 0.02f, 0.13f), Quaternion.Euler(90f, 0f, 0f), mCyanGlow, false);
        CreateBox("Belt_Gold", charObj.transform, new Vector3(0f, -0.22f, 0f), new Vector3(0.42f, 0.08f, 0.32f), mGold, false);
        CreateBox("Leg_L", charObj.transform, new Vector3(-0.10f, -0.44f, 0f), new Vector3(0.12f, 0.36f, 0.14f), mArmor, false);
        CreateBox("Leg_R", charObj.transform, new Vector3(0.10f, -0.44f, 0f), new Vector3(0.12f, 0.36f, 0.14f), mArmor, false);
        CreateBox("Boot_L", charObj.transform, new Vector3(-0.10f, -0.62f, 0.04f), new Vector3(0.13f, 0.10f, 0.20f), mCrimson, false);
        CreateBox("Boot_R", charObj.transform, new Vector3(0.10f, -0.62f, 0.04f), new Vector3(0.13f, 0.10f, 0.20f), mCrimson, false);
        CreateBox("Arm_L", charObj.transform, new Vector3(-0.27f, -0.02f, 0f), new Vector3(0.11f, 0.44f, 0.12f), mCrimson, false);
        CreateBox("Arm_R", charObj.transform, new Vector3(0.27f, -0.02f, 0f), new Vector3(0.11f, 0.44f, 0.12f), mCrimson, false);
        CreateBox("Hand_L", charObj.transform, new Vector3(-0.27f, -0.25f, 0f), new Vector3(0.09f, 0.08f, 0.09f), mGoldGlow, false);
        CreateBox("Hand_R", charObj.transform, new Vector3(0.27f, -0.25f, 0f), new Vector3(0.09f, 0.08f, 0.09f), mGoldGlow, false);
        CreateBox("Head", charObj.transform, new Vector3(0f, 0.46f, 0f), new Vector3(0.32f, 0.32f, 0.30f), mSkin, false);
        CreateBox("Hair_Top", charObj.transform, new Vector3(0f, 0.58f, -0.02f), new Vector3(0.36f, 0.14f, 0.34f), mHair, false);
        CreateBox("Hair_Back", charObj.transform, new Vector3(0f, 0.44f, -0.17f), new Vector3(0.34f, 0.28f, 0.10f), mHair, false);
        CreateBox("Eye_L", charObj.transform, new Vector3(-0.08f, 0.46f, 0.16f), new Vector3(0.05f, 0.04f, 0.02f), mFloor, false);
        CreateBox("Eye_R", charObj.transform, new Vector3(0.08f, 0.46f, 0.16f), new Vector3(0.05f, 0.04f, 0.02f), mFloor, false);

        KarakterOturma ko = charObj.AddComponent<KarakterOturma>();
        ko.bilgisayarOturmaNoktasi = oturmaNoktasi.transform;
        ko.hareketHizi = 2.1f;
        ko.baslangicGecikmesi = 0.9f;
        ko.baslangictaGitsin = true;

        // --- HAFİF UÇUŞAN ENERJİ PARÇACIKLARI ---
        GameObject psObj = new GameObject("Stark_Energy_Particles");
        psObj.transform.SetParent(room.transform);
        psObj.transform.localPosition = new Vector3(0f, 1.8f, 0f);
        ParticleSystem ps = psObj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 4.5f;
        main.startSpeed = 0.18f;
        main.startSize = 0.045f;
        main.startColor = new Color(0f, 0.88f, 1f, 0.65f);
        main.maxParticles = 45;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = ps.emission;
        emission.rateOverTime = 9f;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(6.2f, 2.8f, 6.2f);
        var psr = psObj.GetComponent<ParticleSystemRenderer>();
        psr.sharedMaterial = mHoloCyan;

        // --- KAMERA HIZLI ERİŞİM NOKTALARI ---
        odak.bolumNoktalari = new[] { camHakkimda, camEgitim, camDeneyim, camYetenek, camSertifika };

        // --- MARVEL HOLOGRAFİK HUD ---
        GameObject uiObj = new GameObject("Marvel_CV_UI");
        uiObj.transform.SetParent(root.transform);
        MarvelCVUI ui = uiObj.AddComponent<MarvelCVUI>();
        ui.VarsayilanVerileriYukle();

        // Üretilen Marvel Karakter Kartlarını Sprite olarak ayarla ve UI'ya bağla
        string[] cardPaths =
        {
            "Assets/3DCV/MarvelCards/Card_01_IronMan_Hakkimda.png",
            "Assets/3DCV/MarvelCards/Card_02_DoctorStrange_Akademik.png",
            "Assets/3DCV/MarvelCards/Card_03_SpiderMan_Deneyim.png",
            "Assets/3DCV/MarvelCards/Card_04_CaptainMarvel_Yetenekler.png",
            "Assets/3DCV/MarvelCards/Card_05_CaptainAmerica_Sertifikalar_Iletisim.png"
        };
        for (int i = 0; i < cardPaths.Length && i < ui.bolumler.Count; i++)
        {
            TextureImporter ti = AssetImporter.GetAtPath(cardPaths[i]) as TextureImporter;
            if (ti != null && ti.textureType != TextureImporterType.Sprite)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.SaveAndReimport();
            }
            Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(cardPaths[i]);
            if (sp != null) ui.bolumler[i].gorsel = sp;
        }

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Selection.activeGameObject = root;

        Debug.Log("Marvel / Stark Lab 3D CV üssü başarıyla kuruldu ve sahne kaydedildi! Play'e basıp keşfedebilirsin.");
    }

    static GameObject CreateBox(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat, bool keepCollider = true)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!keepCollider) DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    static GameObject CreateCylinder(string name, Transform parent, Vector3 localPos, Vector3 scale, Quaternion localRot, Material mat, bool keepCollider = true)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = localRot;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!keepCollider) DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    static Transform CreateCamPoint(string name, Transform parent, Vector3 localPos, Vector3 lookAtLocal)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.LookAt(parent.TransformPoint(lookAtLocal));
        return go.transform;
    }

    static void AttachInteraction(GameObject target, Transform camPoint, int index, string title, string subtitle, Color accent)
    {
        EtkilesimliObje eo = target.AddComponent<EtkilesimliObje>();
        eo.kameraNoktasi = camPoint;
        eo.bolumIndex = index;
        eo.etiketBaslik = title;
        eo.etiketAltBaslik = subtitle;
        eo.vurguRengi = accent;
    }

    static void CreateBillboardLabel(string name, Transform parent, Vector3 localPos, string title, string code, Color accent)
    {
        GameObject go = new GameObject(name, typeof(Canvas), typeof(CanvasGroup), typeof(BillboardEtiket));
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = Vector3.one * 0.0045f;

        Canvas c = go.GetComponent<Canvas>();
        c.renderMode = RenderMode.WorldSpace;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(280f, 76f);

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // Arka plan
        GameObject bg = new GameObject("BG", typeof(RectTransform), typeof(Image));
        bg.transform.SetParent(go.transform, false);
        RectTransform bgRt = bg.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        bg.GetComponent<Image>().color = new Color(0.03f, 0.06f, 0.13f, 0.86f);

        // Üst vurgu çizgisi
        GameObject bar = new GameObject("Accent", typeof(RectTransform), typeof(Image));
        bar.transform.SetParent(go.transform, false);
        RectTransform barRt = bar.GetComponent<RectTransform>();
        barRt.anchorMin = new Vector2(0f, 1f);
        barRt.anchorMax = new Vector2(1f, 1f);
        barRt.pivot = new Vector2(0.5f, 1f);
        barRt.anchoredPosition = Vector2.zero;
        barRt.sizeDelta = new Vector2(0f, 6f);
        bar.GetComponent<Image>().color = accent;

        // Küçük kod
        GameObject codeObj = new GameObject("Code", typeof(RectTransform), typeof(Text));
        codeObj.transform.SetParent(go.transform, false);
        Text codeTxt = codeObj.GetComponent<Text>();
        codeTxt.font = font;
        codeTxt.text = code;
        codeTxt.fontSize = 16;
        codeTxt.fontStyle = FontStyle.Bold;
        codeTxt.color = accent;
        codeTxt.alignment = TextAnchor.MiddleCenter;
        RectTransform crt = codeObj.GetComponent<RectTransform>();
        crt.anchorMin = new Vector2(0f, 0.5f);
        crt.anchorMax = new Vector2(1f, 1f);
        crt.offsetMin = new Vector2(8f, -2f);
        crt.offsetMax = new Vector2(-8f, -10f);

        // Ana başlık
        GameObject titleObj = new GameObject("Title", typeof(RectTransform), typeof(Text));
        titleObj.transform.SetParent(go.transform, false);
        Text tTxt = titleObj.GetComponent<Text>();
        tTxt.font = font;
        tTxt.text = title;
        tTxt.fontSize = 28;
        tTxt.fontStyle = FontStyle.Bold;
        tTxt.color = new Color(0.95f, 0.97f, 1f);
        tTxt.alignment = TextAnchor.MiddleCenter;
        RectTransform trt = titleObj.GetComponent<RectTransform>();
        trt.anchorMin = new Vector2(0f, 0f);
        trt.anchorMax = new Vector2(1f, 0.6f);
        trt.offsetMin = new Vector2(8f, 6f);
        trt.offsetMax = new Vector2(-8f, 0f);
    }
}
