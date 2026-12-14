using System;
using System.Collections.Generic;
using UnityEngine;

public enum ParkingResult { NotAttempted, Success, Failed }

public class ParkingRule : RuleBase
{
    [Header("Références")]
    public ParkingSpot spot;
    public CollisionRule collisionRule;
    [Tooltip("Le BoxCollider BodyCollider de la voiture")]
    public BoxCollider carBody;

    [Header("Critères")]
    public float maxAngleDeg = 10f;
    public float cornerTolerance = 0.25f;   // marge en mètres autorisée pour chaque coin
    public bool allowEitherDirection = true;   // la voiture peut finir dans un sens ou dans l'autre
    public bool requireReverse = true;
    public float holdSeconds = 1.5f;           // durée d'arrêt avant évaluation
    public float maneuverMargin = 6f;          // zone de manœuvre autour de la place (m)

    [Header("Gravité si raté")]
    public FaultSeverity failSeverity = FaultSeverity.Serious;

    public override string RuleName => "Créneau";

    public ParkingResult Result { get; private set; } = ParkingResult.NotAttempted;
    public event Action<ParkingResult> Finished;

    bool plotTouched;
    bool reversed;
    bool evaluated;
    float holdTimer;

    void OnEnable()
    {
        if (collisionRule != null) collisionRule.PlotHit += OnPlotHit;
    }

    void OnDisable()
    {
        if (collisionRule != null) collisionRule.PlotHit -= OnPlotHit;
    }

    public override void ResetRule()
    {
        Result = ParkingResult.NotAttempted;
        ClearAttempt();
        if (carBody == null) FindBody();
    }

    void FindBody()
    {
        foreach (BoxCollider b in car.GetComponentsInChildren<BoxCollider>())
        {
            if (b.name == "BodyCollider") { carBody = b; return; }
        }
        carBody = car.GetComponentInChildren<BoxCollider>();
    }

    void ClearAttempt()
    {
        plotTouched = false;
        reversed = false;
        evaluated = false;
        holdTimer = 0f;
    }

    void OnPlotHit(Collider plot)
    {
        // Seuls les plots de cette zone de manœuvre comptent
        if (spot != null && spot.Contains(plot.bounds.center, maneuverMargin))
            plotTouched = true;
    }
    void OnDrawGizmos()
    {
        if (spot == null || carBody == null) return;

        Transform t = carBody.transform;
        Vector3 c = carBody.center;
        Vector3 h = carBody.size * 0.5f;

        for (int sx = -1; sx <= 1; sx += 2)
        {
            for (int sz = -1; sz <= 1; sz += 2)
            {
                Vector3 w = t.TransformPoint(c + new Vector3(sx * h.x, 0f, sz * h.z));
                Gizmos.color = spot.Contains(w, cornerTolerance) ? Color.green : Color.red;
                Gizmos.DrawSphere(w, 0.15f);
            }
        }
    }
    public override void Check()
    {
        if (spot == null || carBody == null) return;

        Vector3 pos = carBody.bounds.center;

        // Hors de la zone de manœuvre : on prépare une nouvelle tentative
        if (!spot.Contains(pos, maneuverMargin))
        {
            ClearAttempt();
            return;
        }

        if (car.IsReversing) reversed = true;

        // Le centre de la voiture doit être dans la place pour que ce soit une tentative
        if (!spot.Contains(pos, 0f))
        {
            evaluated = false;
            holdTimer = 0f;
            return;
        }

        if (evaluated) return;

        if (car.IsStopped) holdTimer += Time.deltaTime;
        else holdTimer = 0f;

        if (holdTimer >= holdSeconds) Evaluate();
    }

    void Evaluate()
    {
        evaluated = true;
        var reasons = new List<string>();

        if (!FullyInside())
            reasons.Add("voiture pas entièrement dans la place");

        float angle = AngleToSpot();
        if (angle > maxAngleDeg)
            reasons.Add($"voiture pas droite ({angle:0}° au lieu de {maxAngleDeg:0}° max)");

        if (plotTouched)
            reasons.Add("plot touché");

        if (requireReverse && !reversed)
            reasons.Add("manœuvre non faite en marche arrière");

        if (reasons.Count == 0)
        {
            Result = ParkingResult.Success;
            Debug.Log($"[ParkingRule] Créneau RÉUSSI (angle {angle:0}°)");
        }
        else
        {
            Result = ParkingResult.Failed;
            Raise(failSeverity, "Créneau raté : " + string.Join(", ", reasons));
        }

        Finished?.Invoke(Result);
    }

    // Les 4 coins de la carrosserie (au niveau du sol) doivent être dans la place
    bool FullyInside()
    {
        Transform t = carBody.transform;
        Vector3 c = carBody.center;
        Vector3 h = carBody.size * 0.5f;

        for (int sx = -1; sx <= 1; sx += 2)
        {
            for (int sz = -1; sz <= 1; sz += 2)
            {
                Vector3 world = t.TransformPoint(c + new Vector3(sx * h.x, 0f, sz * h.z));
                if (!spot.Contains(world, cornerTolerance)) return false;
            }
        }
        return true;
    }

    float AngleToSpot()
    {
        Vector3 a = car.transform.forward; a.y = 0f;
        Vector3 b = spot.transform.forward; b.y = 0f;
        float angle = Vector3.Angle(a, b);
        if (allowEitherDirection && angle > 90f) angle = 180f - angle;
        return angle;
    }

    void OnGUI()
    {
        if (Result == ParkingResult.NotAttempted) return;
        string text = Result == ParkingResult.Success ? "Créneau : RÉUSSI" : "Créneau : RATÉ";
        GUI.Label(new Rect(20, 230, 300, 30), text,
            new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold });
    }
}