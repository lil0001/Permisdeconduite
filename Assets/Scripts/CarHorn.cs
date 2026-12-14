using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CarHorn : MonoBehaviour
{
    public AudioClip hornClip;        // optionnel : un vrai son de klaxon

    public bool IsHonking { get; private set; }

    AudioSource src;

    void Awake()
    {
        src = GetComponent<AudioSource>();
        src.playOnAwake = false;
        src.spatialBlend = 0f;        // son 2D : audible partout

        if (hornClip != null)
        {
            src.clip = hornClip;
            src.loop = false;
        }
        else
        {
            src.clip = MakeHorn();
            src.loop = true;
        }
    }

    public void SetHorn(bool on)
    {
        if (on == IsHonking) return;
        IsHonking = on;
        if (on) src.Play(); else src.Stop();
    }

    // Deux sinusoïdes (420 Hz + 520 Hz) sur 0,5 s : nombre entier de cycles, donc boucle sans clic
    static AudioClip MakeHorn()
    {
        const int rate = 44100;
        int n = rate / 2;
        float[] data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)rate;
            data[i] = 0.25f * (Mathf.Sin(2f * Mathf.PI * 420f * t) + Mathf.Sin(2f * Mathf.PI * 520f * t));
        }
        AudioClip clip = AudioClip.Create("HornGenerated", n, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}