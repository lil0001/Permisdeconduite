using UnityEngine;

public class IndicatorRule : RuleBase
{
    [Header("Détection du virage")]
    public float minSpeedKmh = 3f;            // en dessous : on ne détecte rien
    public float detectAngle = 30f;           // rotation cumulée qui définit un virage
    public float straightRate = 4f;           // °/s : en dessous, on considère qu'on roule droit
    public float straightHoldSeconds = 0.5f;  // durée "tout droit" qui termine un virage

    [Header("Clignotant")]
    public float minLeadSeconds = 1f;         // clignotant activé au moins 1 s avant le début du virage
    public float cancelWindowSeconds = 3f;    // délai pour couper le clignotant après le virage

    public override string RuleName => "Clignotant";

    IndicatorExemptZone[] exemptZones;

    Vector3 prevForward;
    bool hasPrev;

    float accum;               // rotation cumulée (°), + = droite
    bool accumulating;
    float onsetTime;           // instant où la rotation a commencé
    float straightTimer;
    bool turning;

    bool checkCancel;
    float turnEndTime;

    IndicatorMode lastMode;
    float indicatorSince;

    public override void ResetRule()
    {
        exemptZones = FindObjectsByType<IndicatorExemptZone>(FindObjectsSortMode.None);
        ClearTurn();
        hasPrev = false;
        lastMode = car != null ? car.Indicator : IndicatorMode.Off;
        indicatorSince = Time.time;
    }

    public override void Check()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        // Depuis quand le clignotant est-il dans son état actuel ?
        IndicatorMode mode = car.Indicator;
        if (mode != lastMode)
        {
            lastMode = mode;
            indicatorSince = Time.time;
        }

        // Rond-point, créneau, garage : règle suspendue
        if (IsExempt())
        {
            ClearTurn();
            hasPrev = false;
            return;
        }

        // Cap de la voiture, projeté sur le plan horizontal
        Vector3 f = car.transform.forward;
        f.y = 0f;
        if (f.sqrMagnitude < 0.001f) return;
        f.Normalize();

        if (!hasPrev)
        {
            prevForward = f;
            hasPrev = true;
            return;
        }

        float delta = Vector3.SignedAngle(prevForward, f, Vector3.up);   // + = droite
        prevForward = f;

        bool valid = car.SpeedKmh >= minSpeedKmh && !car.IsReversing;
        if (!valid) delta = 0f;
        float rate = delta / dt;

        if (Mathf.Abs(rate) >= straightRate)
        {
            straightTimer = 0f;

            if (!accumulating)
            {
                accumulating = true;
                accum = 0f;
                onsetTime = Time.time;
            }

            accum += delta;

            if (!turning && Mathf.Abs(accum) >= detectAngle)
                StartTurn();
        }
        else
        {
            straightTimer += dt;
            if (straightTimer >= straightHoldSeconds)
            {
                if (turning) EndTurn();
                accum = 0f;
                accumulating = false;
            }
        }

        // Clignotant oublié après le virage
        if (checkCancel)
        {
            if (mode == IndicatorMode.Left || mode == IndicatorMode.Right)
            {
                if (Time.time - turnEndTime >= cancelWindowSeconds)
                {
                    Raise(FaultSeverity.Light, "Clignotant oublié après le virage");
                    checkCancel = false;
                }
            }
            else
            {
                checkCancel = false;   // coupé à temps (ou warnings : pas concerné)
            }
        }
    }

    void StartTurn()
    {
        turning = true;
        checkCancel = false;

        bool right = accum > 0f;
        string side = right ? "droite" : "gauche";
        IndicatorMode expected = right ? IndicatorMode.Right : IndicatorMode.Left;
        IndicatorMode mode = car.Indicator;

        Debug.Log($"[IndicatorRule] virage à {side} détecté ({accum:0}°), clignotant : {mode}");

        if (mode == IndicatorMode.Off || mode == IndicatorMode.Hazard)
            Raise(FaultSeverity.Light, $"Virage à {side} sans clignotant");
        else if (mode != expected)
            Raise(FaultSeverity.Light, $"Clignotant du mauvais côté pour un virage à {side}");
        else if (onsetTime - indicatorSince < minLeadSeconds)
            Raise(FaultSeverity.Light, $"Clignotant activé trop tard avant le virage à {side}");
    }

    void EndTurn()
    {
        turning = false;
        checkCancel = true;
        turnEndTime = Time.time;
    }

    void ClearTurn()
    {
        accum = 0f;
        accumulating = false;
        straightTimer = 0f;
        turning = false;
        checkCancel = false;
    }

    bool IsExempt()
    {
        if (exemptZones == null) return false;
        foreach (IndicatorExemptZone z in exemptZones)
            if (z != null && z.CarInside) return true;
        return false;
    }
}