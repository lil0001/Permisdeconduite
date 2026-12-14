using UnityEngine;

public enum LightState { Green, Orange, Red }

public class TrafficLight : MonoBehaviour
{
    [Header("Lampes")]
    public Renderer redLamp;
    public Renderer orangeLamp;
    public Renderer greenLamp;

    [Header("Durées (secondes)")]
    public float greenTime = 8f;
    public float orangeTime = 2f;
    public float redTime = 8f;

    [Header("Départ")]
    public LightState startState = LightState.Red;
    public float startOffset = 0f;   // pour décaler deux feux entre eux

    public LightState State { get; private set; }
    public float TimeInState => timer;

    float timer;

    void Start()
    {
        SetState(startState);
        timer = startOffset;
    }

    void Update()
    {
        timer += Time.deltaTime;

        switch (State)
        {
            case LightState.Green:
                if (timer >= greenTime) SetState(LightState.Orange);
                break;
            case LightState.Orange:
                if (timer >= orangeTime) SetState(LightState.Red);
                break;
            case LightState.Red:
                if (timer >= redTime) SetState(LightState.Green);
                break;
        }
    }

    void SetState(LightState s)
    {
        State = s;
        timer = 0f;
        SetLamp(redLamp,    new Color(1f, 0.1f, 0.1f), s == LightState.Red);
        SetLamp(orangeLamp, new Color(1f, 0.55f, 0f),  s == LightState.Orange);
        SetLamp(greenLamp,  new Color(0.1f, 1f, 0.2f), s == LightState.Green);
    }

    static void SetLamp(Renderer r, Color c, bool on)
    {
        if (r == null) return;
        Material m = r.material;               // instance propre à cette lampe
        m.SetColor("_BaseColor", on ? c : c * 0.15f);
        if (on)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", c * 2f);
        }
        else
        {
            m.SetColor("_EmissionColor", Color.black);
        }
    }
}