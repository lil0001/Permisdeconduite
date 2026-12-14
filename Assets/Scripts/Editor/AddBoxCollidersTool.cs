#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class AddBoxCollidersTool
{
    // Objets plats ou sans intérêt : pas de collider (le sol est géré par Sol_Collider)
    static readonly string[] skipKeywords =
    {
        "road", "tile", "grass", "sidewalk", "lane", "corner", "intersection",
        "floor", "tree", "bush", "split line"
    };

    [MenuItem("Tools/Ville/Ajouter des BoxColliders à la sélection")]
    static void Run()
    {
        int added = 0, cones = 0;

        foreach (GameObject root in Selection.gameObjects)
        {
            foreach (MeshFilter mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                GameObject go = mf.gameObject;
                if (mf.sharedMesh == null) continue;
                if (go.GetComponent<Collider>() != null) continue;           // déjà un collider
                if (go.GetComponentInParent<Rigidbody>() != null) continue;  // jamais la voiture

                string n = go.name.ToLowerInvariant();
                if (ShouldSkip(n)) continue;

                BoxCollider bc = Undo.AddComponent<BoxCollider>(go);
                bc.center = mf.sharedMesh.bounds.center;
                bc.size = mf.sharedMesh.bounds.size;
                added++;

                if (n.Contains("cone"))
                {
                    Rigidbody rb = Undo.AddComponent<Rigidbody>(go);
                    rb.mass = 2f;
                    cones++;
                }
            }
        }

        Debug.Log($"BoxColliders ajoutés : {added} (dont {cones} cônes avec Rigidbody).");
    }

    static bool ShouldSkip(string lowerName)
    {
        foreach (string k in skipKeywords)
            if (lowerName.Contains(k)) return true;
        return false;
    }
}
#endif