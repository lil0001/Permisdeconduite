using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class IndicatorExemptZone : MonoBehaviour
{
    public bool CarInside { get; private set; }

    void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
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
        Gizmos.color = new Color(1f, 0.9f, 0f, 0.2f);
        Gizmos.DrawCube(c.center, c.size);
    }
}