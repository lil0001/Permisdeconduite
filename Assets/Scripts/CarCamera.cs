using UnityEngine;
using UnityEngine.InputSystem;

public class CarCamera : MonoBehaviour
{
    [Header("Cibles")]
    public Transform car;             // racine Bavaria_Sport-3
    public Transform cockpitAnchor;   // CockpitAnchor

    [Header("Troisième personne")]
    public Vector3 chaseOffset = new Vector3(0f, 2.5f, -6f);
    public float lookHeight = 1.2f;
    public float positionSmooth = 6f;
    public float rotationSmooth = 6f;

    [Header("Champ de vision")]
    public float chaseFov = 60f;
    public float cockpitFov = 70f;

    bool cockpit;
    Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Start()
    {
        // Place la caméra tout de suite derrière la voiture
        transform.position = car.position + YawOnly(car) * chaseOffset;
        transform.LookAt(car.position + Vector3.up * lookHeight);
    }

    void LateUpdate()
    {
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
            cockpit = !cockpit;

        if (cockpit)
        {
            transform.SetPositionAndRotation(cockpitAnchor.position, cockpitAnchor.rotation);
            cam.fieldOfView = cockpitFov;
            cam.nearClipPlane = 0.05f;
            return;
        }

        cam.fieldOfView = chaseFov;
        cam.nearClipPlane = 0.3f;

        Quaternion yaw = YawOnly(car);
        Vector3 targetPos = car.position + yaw * chaseOffset;
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * positionSmooth);

        Vector3 lookTarget = car.position + Vector3.up * lookHeight;
        Quaternion targetRot = Quaternion.LookRotation(lookTarget - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotationSmooth);
    }

    // Garde seulement la rotation horizontale de la voiture,
    // pour que la caméra ne tangue pas avec les bosses
    static Quaternion YawOnly(Transform t)
    {
        Vector3 f = t.forward;
        f.y = 0f;
        if (f.sqrMagnitude < 0.001f) f = Vector3.forward;
        return Quaternion.LookRotation(f.normalized);
    }
}