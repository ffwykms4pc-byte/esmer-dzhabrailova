using System.Collections;
using UnityEngine;

/// <summary>
/// Marvel / Stark Lab temalı yumuşak sinematik arka plan müziği.
/// Özel bir AudioClip verilmezse C# ile otomatik ambient synth döngüsü üretir (WebGL uyumlu).
/// </summary>
public class MarvelMuzik : MonoBehaviour
{
    public static MarvelMuzik Ornek;

    [Header("İsteğe Bağlı Özel Müzik (MP3 / WAV)")]
    public AudioClip ozelMuzik;
    [Range(0f, 1f)] public float hedefSes = 0.28f;

    public bool CaliyorMu { get; private set; }
    public bool SessizMi { get; private set; }

    AudioSource _source;

    void Awake()
    {
        Ornek = this;
        _source = gameObject.AddComponent<AudioSource>();
        _source.loop = true;
        _source.playOnAwake = false;
        _source.volume = 0f;
        _source.spatialBlend = 0f;
    }

    public void Baslat()
    {
        if (CaliyorMu) return;

        if (_source.clip == null)
            _source.clip = ozelMuzik != null ? ozelMuzik : AmbientMuzikUret();

        _source.Play();
        CaliyorMu = true;
        StartCoroutine(SesAcFade());
    }

    public void SesiAcKapat()
    {
        if (!CaliyorMu)
        {
            Baslat();
            SessizMi = false;
            return;
        }

        SessizMi = !SessizMi;
        _source.volume = SessizMi ? 0f : hedefSes;
    }

    IEnumerator SesAcFade()
    {
        float t = 0f;
        while (t < 1.5f)
        {
            t += Time.deltaTime;
            if (!SessizMi)
                _source.volume = Mathf.Lerp(0f, hedefSes, t / 1.5f);
            yield return null;
        }
        if (!SessizMi) _source.volume = hedefSes;
    }

    AudioClip AmbientMuzikUret()
    {
        int sampleRate = 22050;
        float duration = 16f; // 4 akor x 4 saniye
        int totalSamples = Mathf.RoundToInt(sampleRate * duration);
        float[] data = new float[totalSamples];

        // Sinematik minör-epik akor dizisi: Am -> F -> C -> G (Hz)
        float[][] chords =
        {
            new[] { 110.00f, 220.00f, 261.63f, 329.63f }, // Am
            new[] {  87.31f, 174.61f, 220.00f, 261.63f }, // F
            new[] { 130.81f, 261.63f, 329.63f, 392.00f }, // C
            new[] {  98.00f, 196.00f, 246.94f, 293.66f }  // G
        };

        for (int i = 0; i < totalSamples; i++)
        {
            float time = (float)i / sampleRate;
            int chordIdx = Mathf.Min(3, (int)(time / 4f));
            float localT = time - chordIdx * 4f;

            // Akor geçişlerinde yumuşak zarf (click önler)
            float env = Mathf.Sin(Mathf.Clamp01(localT / 4f) * Mathf.PI);
            env = Mathf.Pow(env, 0.35f);

            float[] c = chords[chordIdx];
            float pad = 0f;
            pad += Mathf.Sin(2f * Mathf.PI * c[0] * time) * 0.32f; // derin bas
            pad += Mathf.Sin(2f * Mathf.PI * c[1] * time) * 0.22f;
            pad += Mathf.Sin(2f * Mathf.PI * c[2] * time) * 0.16f;
            pad += Mathf.Sin(2f * Mathf.PI * c[3] * time) * 0.12f;

            // Hafif nabız atan Stark ritmi (her 0.5 saniyede yumuşak pulse)
            float beatT = (time % 0.5f) / 0.5f;
            float pulse = Mathf.Exp(-beatT * 5.5f) * 0.18f * Mathf.Sin(2f * Mathf.PI * c[0] * 2f * time);

            // Yumuşak yüksek parıltı arpeji
            int arpStep = ((int)(time * 2f)) % 3 + 1;
            float arpEnv = Mathf.Exp(-((time % 0.5f) / 0.5f) * 4f);
            float arp = Mathf.Sin(2f * Mathf.PI * (c[arpStep] * 2f) * time) * 0.06f * arpEnv;

            float sample = (pad * env + pulse + arp) * 0.55f;
            data[i] = Mathf.Clamp(sample, -0.9f, 0.9f);
        }

        AudioClip clip = AudioClip.Create("Stark_Ambient_Theme", totalSamples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
