using System.Collections.Generic;
using UnityEngine;

public class RedLightRule : RuleBase
{
    [Header("Point de référence")]
    public Transform frontPoint;

    [Header("Tolérance")]
    [Tooltip("Un feu qui vient de passer au rouge depuis moins de ce délai n'est pas sanctionné")]
    public float redGraceSeconds = 0.3f;

    public override string RuleName => "Feu rouge";

    class State { public bool armed; }

    StopZone[] zones;
    readonly Dictionary<StopZone, State> states = new Dictionary<StopZone, State>();

    public override void ResetRule()
    {
        StopZone[] all = FindObjectsByType<StopZone>(FindObjectsSortMode.None);
        var list = new List<StopZone>();
        foreach (StopZone z in all)
            if (z.trafficLight != null) list.Add(z);   // seulement les zones de feu

        zones = list.ToArray();
        states.Clear();
        foreach (StopZone z in zones) states[z] = new State();
    }

    public override void Check()
    {
        if (zones == null || frontPoint == null) return;

        foreach (StopZone z in zones)
        {
            if (z.line == null) continue;
            State st = states[z];

            // > 0 : pare-chocs avant AVANT la ligne ; <= 0 : ligne franchie
            float side = Vector3.Dot(frontPoint.position - z.line.position, z.line.forward)
                         * z.ApproachSign;

            if (z.CarInside && side > 0f)
                st.armed = true;

            if (st.armed && side <= 0f)
            {
                st.armed = false;

                LightState s = z.trafficLight.State;
                if (s == LightState.Red && z.trafficLight.TimeInState > redGraceSeconds)
                {
                    Raise(FaultSeverity.Serious,
                        $"Feu rouge franchi à {car.SpeedKmh:0} km/h");
                }
                // Vert ou orange : aucune faute
            }

            // On est sorti de la zone en marche arrière, avant la ligne : on réinitialise
            if (!z.CarInside && side > 0f)
                st.armed = false;
        }
    }
}