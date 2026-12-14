using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class SpeedZone : MonoBehaviour
{
    public float speedLimitKmh = 50f;

    void Reset()
    {
        var c = GetComponent<BoxCollider>();
        c.isTrigger = true;
    }

    void OnDrawGizmos()
    {
        var c = GetComponent<BoxCollider>();
        if (c == null) return;
        Gizmos.color = new Color(0f, 0.7f, 1f, 0.25f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(c.center, c.size);
    }
}