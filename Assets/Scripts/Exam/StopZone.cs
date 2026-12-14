using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class StopZone : MonoBehaviour
{
    [Tooltip("Le cube blanc StopLine (son axe Z doit être perpendiculaire à la ligne)")]
    public Transform line;
    [Tooltip("Laisser vide pour un panneau STOP. Renseigner pour une ligne de feu tricolore.")]
    public TrafficLight trafficLight;

    public bool CarInside { get; private set; }

    // +1 ou -1 : de quel côté de la ligne se trouve la zone d'approche
    public float ApproachSign { get; private set; } = 1f;

    BoxCollider box;

    void Reset()
    {
        var c = GetComponent<BoxCollider>();
        c.isTrigger = true;
        c.size = new Vector3(4f, 2f, 10f);
        c.center = new Vector3(0f, 1f, -5f);   // à inverser en +5 si la zone est du mauvais côté
    }

    void Awake()
    {
        box = GetComponent<BoxCollider>();
        box.isTrigger = true;
        ComputeApproachSign();
    }

    void ComputeApproachSign()
    {
        if (line == null) return;
        Vector3 zoneCenter = transform.TransformPoint(box.center);
        float d = Vector3.Dot(zoneCenter - line.position, line.forward);
        ApproachSign = d >= 0f ? 1f : -1f;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<CarState>() != null) CarInside = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<CarState>() != null) CarInside = false;
    }

    void OnDrawGizmos()
    {
        var c = GetComponent<BoxCollider>();
        if (c == null) return;

        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.25f);
        Gizmos.DrawCube(c.center, c.size);

        if (line != null)
        {
            Gizmos.matrix = Matrix4x4.identity;
            Gizmos.color = Color.yellow;
            Vector3 p = line.position + Vector3.up * 0.1f;
            Gizmos.DrawLine(p - line.right * 2f, p + line.right * 2f);   // la ligne de stop
        }
    }
}