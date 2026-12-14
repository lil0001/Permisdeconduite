using UnityEngine;

public class CarZoneTracker : MonoBehaviour
{
    public float CurrentLimitKmh { get; private set; } = 50f;
    public bool showOnScreen = true;

    SpeedZone current;

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out SpeedZone zone))
        {
            current = zone;
            CurrentLimitKmh = zone.speedLimitKmh;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out SpeedZone zone) && zone == current)
            current = null;   // on garde la dernière limite jusqu'à la prochaine zone
    }

    void OnGUI()
    {
        if (!showOnScreen) return;
        GUI.Label(new Rect(20, 60, 300, 30), $"Limite : {CurrentLimitKmh:0} km/h",
            new GUIStyle(GUI.skin.label) { fontSize = 20 });
    }
}