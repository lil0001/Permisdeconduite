using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ParkingSpot : MonoBehaviour
{
    BoxCollider box;

    void Reset()
    {
        var c = GetComponent<BoxCollider>();
        c.isTrigger = true;
        c.size = new Vector3(2.8f, 3f, 6.5f);   // largeur X, hauteur Y, longueur Z (le long de la route)
        c.center = new Vector3(0f, 1.5f, 0f);
    }

    void Awake()
    {
        box = GetComponent<BoxCollider>();
        box.isTrigger = true;
    }

    // Le point (en X et Z seulement) est-il dans la place, avec une marge éventuelle ?
    public bool Contains(Vector3 worldPoint, float margin = 0f)
    {
        if (box == null) box = GetComponent<BoxCollider>();
        Vector3 p = transform.InverseTransformPoint(worldPoint) - box.center;
        Vector3 h = box.size * 0.5f;
        return Mathf.Abs(p.x) <= h.x + margin && Mathf.Abs(p.z) <= h.z + margin;
    }

    void OnDrawGizmos()
    {
        var c = GetComponent<BoxCollider>();
        if (c == null) return;

        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0f, 1f, 0.3f, 0.25f);
        Gizmos.DrawCube(c.center, c.size);

        // Flèche = axe de la place (la voiture doit être parallèle à cet axe)
        Gizmos.color = Color.cyan;
        Vector3 start = c.center + Vector3.down * (c.size.y * 0.5f - 0.1f);
        Gizmos.DrawLine(start - Vector3.forward * (c.size.z * 0.5f), start + Vector3.forward * (c.size.z * 0.5f));
    }
}