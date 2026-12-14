using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

public class Examiner : MonoBehaviour
{
    [Header("Références")]
    public CarState car;
    public Transform rulesRoot;          // objet parent des règles (sinon cet objet)

    [Header("Seuils de décision")]
    public int maxLightFaults = 5;       // au-delà : ajourné
    public int maxSeriousFaults = 0;     // au-delà : ajourné (0 = une faute grave suffit)

    [Header("Créneau")]
    public ParkingRule parking;
    public bool requireParkingSuccess = true;

    [Header("Démarrage")]
    public bool startOnPlay = true;

    public IReadOnlyList<Fault> Faults => faults;
    public bool IsRunning { get; private set; }
    public bool Finished { get; private set; }
    public bool Passed { get; private set; }

    public int LightCount { get; private set; }
    public int SeriousCount { get; private set; }

    public event Action<Fault> FaultAdded;
    public event Action<bool> ExamEnded;

    readonly List<Fault> faults = new List<Fault>();
    IRule[] rules;
    float startTime;

    void Awake()
    {
        Transform root = rulesRoot != null ? rulesRoot : transform;
        rules = root.GetComponentsInChildren<IRule>(true);
    }

    void OnEnable()
    {
        if (rules == null) return;
        foreach (IRule r in rules) r.FaultRaised += OnFault;
    }

    void OnDisable()
    {
        if (rules == null) return;
        foreach (IRule r in rules) r.FaultRaised -= OnFault;
    }

    void Start()
    {
        if (startOnPlay) StartExam();
    }

    public void StartExam()
    {
        faults.Clear();
        LightCount = 0;
        SeriousCount = 0;
        foreach (IRule r in rules) r.ResetRule();
        startTime = Time.time;
        IsRunning = true;
        Finished = false;
        Passed = false;
    }

    void Update()
    {
        if (!IsRunning) return;

        foreach (IRule r in rules) r.Check();

        // Touche de test : Entrée termine l'examen (la zone de garage le fait aussi)
        if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
            EndExam();
    }

    void OnFault(Fault f)
    {
        if (!IsRunning) return;

        f.time = Time.time - startTime;
        f.position = car.transform.position;
        faults.Add(f);

        if (f.severity == FaultSeverity.Serious) SeriousCount++;
        else LightCount++;

        Debug.Log($"FAUTE [{f.severity}] {f.rule} à {FormatTime(f.time)} : {f.description}");
        FaultAdded?.Invoke(f);
    }

    public void EndExam()
    {
        if (!IsRunning) return;

        IsRunning = false;
        Finished = true;

        bool parkingOk = !requireParkingSuccess || parking == null
                         || parking.Result == ParkingResult.Success;

        Passed = SeriousCount <= maxSeriousFaults
                 && LightCount <= maxLightFaults
                 && parkingOk;

        Debug.Log(BuildReport());
        ExamEnded?.Invoke(Passed);
    }

    public string BuildReport()
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== RAPPORT D'EXAMEN ===");
        sb.AppendLine($"Fautes légères : {LightCount}  |  Fautes graves : {SeriousCount}");

        if (parking != null)
        {
            sb.AppendLine("Créneau : " + (parking.Result == ParkingResult.Success ? "réussi"
                : parking.Result == ParkingResult.Failed ? "raté" : "non effectué"));
        }

        foreach (Fault f in faults)
        {
            sb.AppendLine($"- [{(f.severity == FaultSeverity.Serious ? "GRAVE" : "légère")}] " +
                          $"{f.rule} à {FormatTime(f.time)} — {f.description} " +
                          $"(x={f.position.x:0}, z={f.position.z:0})");
        }

        sb.AppendLine(Passed ? "DÉCISION : REÇU" : "DÉCISION : AJOURNÉ");
        return sb.ToString();
    }

    static string FormatTime(float t) => $"{(int)(t / 60):00}:{(int)(t % 60):00}";

    // HUD pendant l'examen (le rapport final est affiché par ReportUI)
    void OnGUI()
    {
        if (!IsRunning) return;

        var style = new GUIStyle(GUI.skin.label) { fontSize = 16 };
        float x = Screen.width - 460f;

        string text = $"Fautes : {LightCount} légères / {SeriousCount} graves";
        int start = Mathf.Max(0, faults.Count - 4);
        for (int i = start; i < faults.Count; i++)
            text += $"\n{FormatTime(faults[i].time)}  {faults[i].rule} : {faults[i].description}";
        GUI.Label(new Rect(x, 20, 440, 180), text, style);
    }
}