using System;
using System.Collections.Generic;
using UnityEngine;

public class CollisionRule : RuleBase
{
    [Header("Source")]
    public CollisionReporter reporter;

    [Header("Filtrage")]
    [Tooltip("Couches à ne jamais sanctionner (barrières de décor, etc.)")]
    public LayerMask ignoreLayers = 0;
    [Tooltip("Un contact dont la normale pointe vers le haut (> cette valeur) est du sol ou une rampe")]
    public float floorNormalY = 0.7f;
    [Tooltip("En dessous de cette vitesse d'impact, on ignore (évite le bruit physique)")]
    public float minImpactKmh = 0.3f;
    [Tooltip("Délai avant de resanctionner le même objet")]
    public float sameObjectCooldown = 2f;

    [Header("Gravité")]
    [Tooltip("À partir de cette vitesse d'impact, la faute est grave")]
    public float seriousImpactKmh = 10f;
    [Tooltip("Objets toujours sanctionnés légèrement (plots), repérés par leur nom")]
    public string[] lightObjectKeywords = { "cone", "bollard", "plot" };

    public override string RuleName => "Collision";
    public event Action<Collider> PlotHit;

    readonly Dictionary<Collider, float> lastHit = new Dictionary<Collider, float>();

    void OnEnable()
    {
        if (reporter != null) reporter.Hit += OnHit;
    }

    void OnDisable()
    {
        if (reporter != null) reporter.Hit -= OnHit;
    }

    public override void ResetRule()
    {
        lastHit.Clear();
    }

    // Les collisions arrivent par événement : rien à faire à chaque frame
    public override void Check() { }

    void OnHit(Collision c)
    {
        Collider other = c.collider;
        if (other == null) return;

        // Couches ignorées
        if (((1 << other.gameObject.layer) & ignoreLayers.value) != 0) return;

        // Sol, route, rampe : toutes les normales de contact pointent vers le haut
        bool onlyFloor = true;
        for (int i = 0; i < c.contactCount; i++)
        {
            if (c.GetContact(i).normal.y < floorNormalY)
            {
                onlyFloor = false;
                break;
            }
        }
        if (onlyFloor) return;

        // Pas de choc négligeable
        float impactKmh = c.relativeVelocity.magnitude * 3.6f;
        if (impactKmh < minImpactKmh) return;

        // Pas deux fautes pour le même objet en rafale (rebonds)
        if (lastHit.TryGetValue(other, out float t) && Time.time - t < sameObjectCooldown) return;
        lastHit[other] = Time.time;

        string objName = other.name;
        string lower = objName.ToLowerInvariant();

        bool isPlot = false;
        foreach (string k in lightObjectKeywords)
        {
            if (lower.Contains(k)) { isPlot = true; break; }
        }

        if (isPlot)
        {
            PlotHit?.Invoke(other);
            Raise(FaultSeverity.Light, $"Contact avec un plot ({objName}) à {impactKmh:0} km/h");
        }
        else if (impactKmh >= seriousImpactKmh)
            Raise(FaultSeverity.Serious, $"Collision avec {objName} à {impactKmh:0} km/h");
        else
            Raise(FaultSeverity.Light, $"Contact avec {objName} à {impactKmh:0} km/h");
    }
}