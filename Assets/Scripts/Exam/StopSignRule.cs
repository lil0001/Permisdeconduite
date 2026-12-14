using System.Collections.Generic;
using UnityEngine;

public class StopSignRule : RuleBase
{
    [Header("Point de référence")]
    [Tooltip("Objet enfant de la voiture placé au milieu du pare-chocs avant")]
    public Transform frontPoint;

    [Header("Gravité")]
    [Tooltip("En dessous : faute légère (ex. 'rolling stop'). Au-dessus : faute grave")]
    public float seriousSpeedKmh = 10f;

    public override string RuleName => "Stop";

    class State { public bool armed; public bool stopped; }

    StopZone[] zones;
    readonly Dictionary<StopZone, State> states = new Dictionary<StopZone, State>();

    public override void ResetRule()
    {
        StopZone[] all = FindObjectsByType<StopZone>(FindObjectsSortMode.None);
        var list = new List<StopZone>();
        foreach (StopZone z in all)
            if (z.trafficLight == null) list.Add(z);   // seulement les vrais stops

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

            // > 0 : le pare-chocs avant est AVANT la ligne ; <= 0 : il l'a franchie
            float side = Vector3.Dot(frontPoint.position - z.line.position, z.line.forward)
                         * z.ApproachSign;

            if (z.CarInside && side > 0f)
            {
                st.armed = true;
                if (car.IsStopped) st.stopped = true;
            }

            if (st.armed && side <= 0f)
            {
                if (!st.stopped)
                {
                    float v = car.SpeedKmh;
                    FaultSeverity sev = v >= seriousSpeedKmh ? FaultSeverity.Serious : FaultSeverity.Light;
                    Raise(sev, $"Stop non respecté : ligne franchie à {v:0} km/h sans arrêt complet");
                }
                st.armed = false;
                st.stopped = false;
            }

            // Sortie de la zone en marche arrière, avant la ligne : on réinitialise
            if (!z.CarInside && side > 0f)
            {
                st.armed = false;
                st.stopped = false;
            }
        }
    }
}