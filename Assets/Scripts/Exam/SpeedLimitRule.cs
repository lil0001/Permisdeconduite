using UnityEngine;

public class SpeedLimitRule : RuleBase
{
    [Header("Tolérances")]
    public float toleranceKmh = 2f;         // marge au-dessus de la limite
    public float minOverDuration = 1f;      // durée minimale du dépassement avant faute
    public float seriousOverKmh = 20f;      // à partir de cet excès : faute grave
    public float zoneChangeGrace = 2f;      // délai pour ralentir après un changement de zone

    public override string RuleName => "Vitesse";

    float overTimer;
    float grace;
    float lastLimit = -1f;
    bool lightRaised;
    bool seriousRaised;

    public override void ResetRule()
    {
        overTimer = 0f;
        grace = 0f;
        lastLimit = -1f;
        lightRaised = false;
        seriousRaised = false;
    }

    public override void Check()
    {
        float limit = car.SpeedLimitKmh;

        // Changement de zone : on laisse le temps de ralentir et on repart d'un épisode neuf
        if (!Mathf.Approximately(limit, lastLimit))
        {
            if (lastLimit > 0f) grace = zoneChangeGrace;
            lastLimit = limit;
            overTimer = 0f;
            lightRaised = false;
            seriousRaised = false;
        }

        if (grace > 0f)
        {
            grace -= Time.deltaTime;
            return;
        }

        float over = car.SpeedKmh - limit;

        if (over > toleranceKmh)
        {
            overTimer += Time.deltaTime;
            if (overTimer < minOverDuration) return;

            if (over >= seriousOverKmh)
            {
                if (!seriousRaised)
                {
                    seriousRaised = true;
                    lightRaised = true;
                    Raise(FaultSeverity.Serious,
                        $"Excès de vitesse important : {car.SpeedKmh:0} km/h pour {limit:0}");
                }
            }
            else if (!lightRaised)
            {
                lightRaised = true;
                Raise(FaultSeverity.Light,
                    $"Dépassement de vitesse : {car.SpeedKmh:0} km/h pour {limit:0}");
            }
        }
        else
        {
            overTimer = 0f;
            // L'épisode ne se termine que lorsqu'on repasse sous la limite
            if (over <= 0f)
            {
                lightRaised = false;
                seriousRaised = false;
            }
        }
    }
}