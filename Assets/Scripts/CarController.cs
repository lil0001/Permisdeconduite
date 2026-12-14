using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider wheelFL;
    public WheelCollider wheelFR;
    public WheelCollider wheelRL;
    public WheelCollider wheelRR;

    [Header("Roues visuelles (meshes)")]
    public Transform meshFL;
    public Transform meshFR;
    public Transform meshRL;
    public Transform meshRR;

    [Header("Moteur et freins")]
    public float motorTorque = 1200f;      // par roue motrice
    public float reverseTorque = 700f;
    public float brakeTorque = 3500f;
    public float handbrakeTorque = 6000f;
    public float engineBrake = 400f;       // frein moteur quand on lâche l'accélérateur
    public float maxSpeedKmh = 110f;
    public float maxReverseKmh = 25f;
    public bool allWheelDrive = false;     // false = propulsion (roues arrière)

    [Header("Direction")]
    public float maxSteerAngle = 32f;      // à l'arrêt
    public float minSteerAngle = 5f;       // à grande vitesse
    public float steerReferenceKmh = 90f;  // vitesse où l'angle est minimal
    public float steerSpeed = 6f;          // rapidité du volant

    [Header("Stabilité")]
    public Transform centerOfMass;
    public float downforce = 30f;

    [Header("Debug")]
    public bool showSpeedOnScreen = true;

    // État lisible par les autres scripts (futur CarState, règles)
    public float SpeedKmh { get; private set; }
    public float ForwardSpeed { get; private set; }   // m/s, négatif en marche arrière
    public bool IsStopped => SpeedKmh < 0.5f;
    public bool IsBraking { get; private set; }
    public bool HandbrakeOn => handbrake;
    public float SteerAngle => currentSteer;

    Rigidbody rb;
    float throttleInput;   // -1 (marche arrière / frein) à +1 (accélération)
    float steerInput;      // -1 (gauche) à +1 (droite)
    bool handbrake;
    float currentSteer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (centerOfMass != null)
            rb.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);

        // Plus de sous-étapes physiques à basse vitesse = moins de glissement
        wheelFL.ConfigureVehicleSubsteps(5f, 12, 15);
    }

    // Appelé par CarInput
    public void SetInput(float throttle, float steer, bool hand)
    {
        throttleInput = Mathf.Clamp(throttle, -1f, 1f);
        steerInput = Mathf.Clamp(steer, -1f, 1f);
        handbrake = hand;
    }

    void FixedUpdate()
    {
        Vector3 v = rb.linearVelocity;
        ForwardSpeed = Vector3.Dot(v, transform.forward);
        SpeedKmh = v.magnitude * 3.6f;

        ApplySteering();
        ApplyDriveAndBrakes();

        // Appui aérodynamique simple : plus de grip à haute vitesse
        rb.AddForce(-transform.up * downforce * v.magnitude);
    }

    void ApplySteering()
    {
        float speedFactor = Mathf.Clamp01(SpeedKmh / steerReferenceKmh);
        float maxAngle = Mathf.Lerp(maxSteerAngle, minSteerAngle, speedFactor);
        float target = maxAngle * steerInput;

        currentSteer = Mathf.Lerp(currentSteer, target, Time.fixedDeltaTime * steerSpeed);
        wheelFL.steerAngle = currentSteer;
        wheelFR.steerAngle = currentSteer;
    }

    void ApplyDriveAndBrakes()
    {
        float motor = 0f;
        float brake = 0f;
        float kmh = ForwardSpeed * 3.6f;

        if (throttleInput > 0.01f)
        {
            if (ForwardSpeed < -0.5f)
                brake = brakeTorque * throttleInput;          // on recule : on freine
            else if (kmh < maxSpeedKmh)
                motor = motorTorque * throttleInput;
        }
        else if (throttleInput < -0.01f)
        {
            if (ForwardSpeed > 0.5f)
                brake = brakeTorque * -throttleInput;         // on avance : on freine
            else if (kmh > -maxReverseKmh)
                motor = reverseTorque * throttleInput;        // marche arrière (négatif)
        }
        else
        {
            brake = engineBrake;                              // pas d'accélérateur
        }
        IsBraking = handbrake || brake > engineBrake + 1f;
        // Couple moteur
        wheelRL.motorTorque = motor;
        wheelRR.motorTorque = motor;
        wheelFL.motorTorque = allWheelDrive ? motor : 0f;
        wheelFR.motorTorque = allWheelDrive ? motor : 0f;

        // Freins
        wheelFL.brakeTorque = brake;
        wheelFR.brakeTorque = brake;

        float rearBrake = handbrake ? handbrakeTorque : brake;
        wheelRL.brakeTorque = rearBrake;
        wheelRR.brakeTorque = rearBrake;
    }

    void Update()
    {
        UpdateWheelPose(wheelFL, meshFL);
        UpdateWheelPose(wheelFR, meshFR);
        UpdateWheelPose(wheelRL, meshRL);
        UpdateWheelPose(wheelRR, meshRR);
    }

    void UpdateWheelPose(WheelCollider wc, Transform mesh)
    {
        if (mesh == null) return;
        wc.GetWorldPose(out Vector3 pos, out Quaternion rot);
        mesh.SetPositionAndRotation(pos, rot);
    }

    void OnGUI()
    {
        if (!showSpeedOnScreen) return;
        GUI.Label(new Rect(20, 20, 300, 40), $"{SpeedKmh:0} km/h",
            new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold });
    }
}