using UnityEngine;

public class CarState : MonoBehaviour
{
    [Header("Références")]
    public CarController car;
    public CarLights lights;
    public CarHorn horn;
    public CarZoneTracker zones;

    [Header("Seuil d'arrêt")]
    public float stoppedThresholdKmh = 0.5f;

    [Header("Debug")]
    public bool showHud = true;

    public float SpeedKmh => car.SpeedKmh;
    public bool IsStopped => car.SpeedKmh < stoppedThresholdKmh;
    public bool IsMoving => !IsStopped;
    public bool IsReversing => car.ForwardSpeed < -0.3f;

    public IndicatorMode Indicator => lights.Indicator;
    public bool IndicatorLeft  => lights.Indicator == IndicatorMode.Left;
    public bool IndicatorRight => lights.Indicator == IndicatorMode.Right;
    public bool IndicatorAny   => lights.Indicator != IndicatorMode.Off;

    public bool HeadlightsOn => lights.HeadlightsOn;
    public bool HornOn => horn != null && horn.IsHonking;
    public bool HandbrakeOn => car.HandbrakeOn;
    public float SpeedLimitKmh => zones != null ? zones.CurrentLimitKmh : 50f;

    void OnGUI()
    {
        if (!showHud) return;
        string text =
            $"Clignotant : {Indicator}\n" +
            $"Phares : {(HeadlightsOn ? "ON" : "off")}\n" +
            $"Frein à main : {(HandbrakeOn ? "ON" : "off")}\n" +
            $"Arrêt : {(IsStopped ? "oui" : "non")}";
        GUI.Label(new Rect(20, 100, 320, 120), text,
            new GUIStyle(GUI.skin.label) { fontSize = 18 });
    }
}