using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReportUI : MonoBehaviour
{
    [Header("Références")]
    public Examiner examiner;
    public CarController carController;
    public CarInput carInput;
    [Tooltip("Parent 'Ville' : sert à cadrer la carte")]
    public Transform cityRoot;

    [Header("Carte")]
    public float trailInterval = 0.5f;
    public Vector2 fallbackMin = new Vector2(-60f, -60f);
    public Vector2 fallbackMax = new Vector2(60f, 60f);

    readonly List<Vector2> trail = new List<Vector2>();
    float trailTimer;
    bool visible;
    Vector2 scroll;
    Vector2 worldMin, worldMax;

    void OnEnable()  { if (examiner != null) examiner.ExamEnded += OnExamEnded; }
    void OnDisable() { if (examiner != null) examiner.ExamEnded -= OnExamEnded; }

    void Start()
    {
        ComputeWorldBounds();
    }

    void ComputeWorldBounds()
    {
        worldMin = fallbackMin;
        worldMax = fallbackMax;
        if (cityRoot == null) return;

        bool first = true;
        Bounds b = new Bounds();
        foreach (Renderer r in cityRoot.GetComponentsInChildren<Renderer>())
        {
            if (!r.enabled) continue;            // ignore le sol invisible
            if (first) { b = r.bounds; first = false; }
            else b.Encapsulate(r.bounds);
        }
        if (first) return;

        worldMin = new Vector2(b.min.x, b.min.z);
        worldMax = new Vector2(b.max.x, b.max.z);
    }

    void Update()
    {
        if (examiner == null || !examiner.IsRunning) return;

        trailTimer += Time.deltaTime;
        if (trailTimer >= trailInterval)
        {
            trailTimer = 0f;
            Vector3 p = examiner.car.transform.position;
            trail.Add(new Vector2(p.x, p.z));
        }
    }

    void OnExamEnded(bool passed)
    {
        visible = true;
        // On bloque la voiture : commandes coupées, frein à main serré
        if (carInput != null) carInput.enabled = false;
        if (carController != null) carController.SetInput(0f, 0f, true);
    }

    void OnGUI()
    {
        if (!visible) return;

        GUI.color = new Color(0f, 0f, 0f, 0.8f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float m = 40f;
        Rect panel = new Rect(m, m, Screen.width - 2 * m, Screen.height - 2 * m);
        float leftW = panel.width * 0.48f;
        Rect left = new Rect(panel.x, panel.y, leftW, panel.height);
        Rect map = new Rect(panel.x + leftW + 20f, panel.y, panel.width - leftW - 20f, panel.height - 60f);

        DrawReport(left);
        DrawMap(map);
    }

    void DrawReport(Rect area)
    {
        var title = new GUIStyle(GUI.skin.label) { fontSize = 40, fontStyle = FontStyle.Bold };
        title.normal.textColor = examiner.Passed ? new Color(0.3f, 1f, 0.4f) : new Color(1f, 0.35f, 0.3f);

        var normal = new GUIStyle(GUI.skin.label) { fontSize = 18, wordWrap = true };

        GUILayout.BeginArea(area);
        GUILayout.Label(examiner.Passed ? "REÇU" : "AJOURNÉ", title);
        GUILayout.Label($"Fautes légères : {examiner.LightCount} (max {examiner.maxLightFaults})   |   " +
                        $"Fautes graves : {examiner.SeriousCount} (max {examiner.maxSeriousFaults})", normal);

        if (examiner.parking != null)
        {
            string p = examiner.parking.Result == ParkingResult.Success ? "réussi"
                     : examiner.parking.Result == ParkingResult.Failed ? "raté" : "non effectué";
            GUILayout.Label("Créneau : " + p, normal);
        }

        GUILayout.Space(10);
        scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(area.height - 170));

        IReadOnlyList<Fault> faults = examiner.Faults;
        if (faults.Count == 0) GUILayout.Label("Aucune faute.", normal);

        for (int i = 0; i < faults.Count; i++)
        {
            Fault f = faults[i];
            var s = new GUIStyle(normal);
            s.normal.textColor = f.severity == FaultSeverity.Serious ? new Color(1f, 0.4f, 0.35f)
                                                                     : new Color(1f, 0.9f, 0.3f);
            int t = (int)f.time;
            GUILayout.Label($"{i + 1}. [{t / 60:00}:{t % 60:00}] {f.rule} — {f.description} " +
                            $"(x={f.position.x:0}, z={f.position.z:0})", s);
        }

        GUILayout.EndScrollView();

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Recommencer", GUILayout.Height(40)))
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        if (GUILayout.Button("Quitter", GUILayout.Height(40)))
            Application.Quit();
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }

    void DrawMap(Rect r)
    {
        GUI.color = new Color(0.12f, 0.12f, 0.15f, 1f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);

        float w = Mathf.Max(1f, worldMax.x - worldMin.x);
        float h = Mathf.Max(1f, worldMax.y - worldMin.y);
        float scale = Mathf.Min(r.width / w, r.height / h) * 0.92f;

        // coin bas-gauche de la carte, en coordonnées GUI
        float ox = r.center.x - w * scale * 0.5f;
        float oy = r.center.y + h * scale * 0.5f;

        // Trajet
        GUI.color = new Color(0.3f, 0.9f, 1f, 0.9f);
        foreach (Vector2 p in trail)
        {
            Vector2 s = new Vector2(ox + (p.x - worldMin.x) * scale, oy - (p.y - worldMin.y) * scale);
            GUI.DrawTexture(new Rect(s.x - 2f, s.y - 2f, 4f, 4f), Texture2D.whiteTexture);
        }

        // Fautes
        var label = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold };
        label.normal.textColor = Color.white;

        IReadOnlyList<Fault> faults = examiner.Faults;
        for (int i = 0; i < faults.Count; i++)
        {
            Fault f = faults[i];
            Vector2 s = new Vector2(ox + (f.position.x - worldMin.x) * scale,
                                    oy - (f.position.z - worldMin.y) * scale);

            GUI.color = f.severity == FaultSeverity.Serious ? new Color(1f, 0.25f, 0.2f)
                                                            : new Color(1f, 0.9f, 0.2f);
            GUI.DrawTexture(new Rect(s.x - 7f, s.y - 7f, 14f, 14f), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(s.x + 8f, s.y - 12f, 40f, 24f), (i + 1).ToString(), label);
        }

        GUI.color = Color.white;
        GUI.Label(new Rect(r.x + 8f, r.yMax + 4f, r.width, 24f),
            "Carte des fautes : jaune = légère, rouge = grave, points bleus = trajet");
    }
}