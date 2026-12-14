using System.Collections.Generic;
using UnityEngine;

public enum IndicatorMode { Off, Left, Right, Hazard }

public class CarLights : MonoBehaviour
{
    [Header("Références")]
    public CarController car;
    public Light[] headlightLights;          // optionnel : 2 Spot Lights
    public Light[] leftIndicatorLights;    // IndicatorFL + IndicatorRL
    public Light[] rightIndicatorLights;   // IndicatorFR + IndicatorRR
    [Header("Clignotants")]
    public float blinkPeriod = 0.7f;         // durée d'un cycle allumé+éteint
    public bool autoCancel = false;          // laisser false : l'oubli doit être une faute

    [Header("Émission")]
    public float emissionIntensity = 3f;

    public IndicatorMode Indicator { get; private set; } = IndicatorMode.Off;
    public bool HeadlightsOn { get; private set; }
    public bool BlinkPhaseOn { get; private set; }   // vrai pendant la phase allumée

    readonly List<Material> leftMats = new List<Material>();
    readonly List<Material> rightMats = new List<Material>();
    readonly List<Material> tailMats = new List<Material>();
    readonly List<Material> reverseMats = new List<Material>();
    readonly List<Material> headMats = new List<Material>();

    static readonly Color Orange = new Color(1f, 0.55f, 0f);
    static readonly Color Red = new Color(1f, 0.05f, 0.05f);
    static readonly Color White = new Color(1f, 1f, 0.9f);

    bool steeredHard;
    static void SetLights(Light[] lights, bool on)
    {
        if (lights == null) return;
        foreach (Light l in lights)
            if (l != null) l.enabled = on;
    }
    void Awake()
    {
        // .materials crée des instances : les matériaux originaux du pack ne sont pas modifiés
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            Material[] mats = r.materials;
            foreach (Material m in mats)
            {
                string n = m.name.Replace(" (Instance)", "").Trim();
                switch (n)
                {
                    case "Left_Indicator":  leftMats.Add(m); break;
                    case "Right_Indicator": rightMats.Add(m); break;
                    case "TailLight":       tailMats.Add(m); break;
                    case "ReverseLight":    reverseMats.Add(m); break;
                    case "LowBeam":
                    case "High_LowBeam":    headMats.Add(m); break;
                }
            }
        }

        Debug.Log($"CarLights : gauche={leftMats.Count}, droite={rightMats.Count}, " +
                  $"arrière={tailMats.Count}, recul={reverseMats.Count}, phares={headMats.Count}");
    }

    // --- Commandes appelées par CarInput ---
    public void ToggleLeft()   => Indicator = Indicator == IndicatorMode.Left  ? IndicatorMode.Off : IndicatorMode.Left;
    public void ToggleRight()  => Indicator = Indicator == IndicatorMode.Right ? IndicatorMode.Off : IndicatorMode.Right;
    public void ToggleHazard() => Indicator = Indicator == IndicatorMode.Hazard ? IndicatorMode.Off : IndicatorMode.Hazard;
    public void ToggleHeadlights() => HeadlightsOn = !HeadlightsOn;

    void Update()
    {
        // Phase du clignotement : allumé pendant la première moitié du cycle
        BlinkPhaseOn = Mathf.Repeat(Time.time, blinkPeriod) < blinkPeriod * 0.5f;

        if (autoCancel) HandleAutoCancel();

        bool leftActive  = Indicator == IndicatorMode.Left  || Indicator == IndicatorMode.Hazard;
        bool rightActive = Indicator == IndicatorMode.Right || Indicator == IndicatorMode.Hazard;

        SetEmission(leftMats,  Orange, leftActive  && BlinkPhaseOn ? 1f : 0f);
        SetEmission(rightMats, Orange, rightActive && BlinkPhaseOn ? 1f : 0f);
        SetLights(leftIndicatorLights,  leftActive  && BlinkPhaseOn);
        SetLights(rightIndicatorLights, rightActive && BlinkPhaseOn);

        // Feux arrière : faibles si phares allumés, vifs si on freine
        float tail = car.IsBraking ? 1f : (HeadlightsOn ? 0.35f : 0f);
        SetEmission(tailMats, Red, tail);

        // Feu de recul
        SetEmission(reverseMats, White, car.ForwardSpeed < -0.3f ? 1f : 0f);

        // Phares
        SetEmission(headMats, White, HeadlightsOn ? 1f : 0f);
        foreach (Light l in headlightLights)
            if (l != null) l.enabled = HeadlightsOn;
    }

    // Option : coupe le clignotant quand le volant revient au centre après un virage
    void HandleAutoCancel()
    {
        if (Indicator != IndicatorMode.Left && Indicator != IndicatorMode.Right) return;

        float a = Mathf.Abs(car.SteerAngle);
        if (a > 15f) steeredHard = true;
        else if (a < 3f && steeredHard)
        {
            Indicator = IndicatorMode.Off;
            steeredHard = false;
        }
    }

    void SetEmission(List<Material> mats, Color c, float k)
    {
        foreach (Material m in mats)
        {
            if (k > 0f)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", c * emissionIntensity * k);
            }
            else
            {
                m.SetColor("_EmissionColor", Color.black);
            }
        }
    }
}