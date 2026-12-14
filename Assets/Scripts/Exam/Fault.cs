using UnityEngine;

public enum FaultSeverity { Light, Serious }

[System.Serializable]
public class Fault
{
    public string rule;
    public FaultSeverity severity;
    public string description;
    public float time;           // instant depuis le début de l'examen (rempli par l'Examiner)
    public Vector3 position;     // lieu de la voiture (rempli par l'Examiner)

    public Fault(string rule, FaultSeverity severity, string description)
    {
        this.rule = rule;
        this.severity = severity;
        this.description = description;
    }
}