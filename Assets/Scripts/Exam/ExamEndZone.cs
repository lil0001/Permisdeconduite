using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ExamEndZone : MonoBehaviour
{
    public Examiner examiner;
    public CarState car;
    public float holdSeconds = 2f;

    bool inside;
    float timer;

    void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<CarState>() != null) inside = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<CarState>() != null) inside = false;
    }

    void Update()
    {
        if (!inside || examiner == null || !examiner.IsRunning)
        {
            timer = 0f;
            return;
        }

        if (car.IsStopped) timer += Time.deltaTime;
        else timer = 0f;

        if (timer >= holdSeconds) examiner.EndExam();
    }

    void OnDrawGizmos()
    {
        var c = GetComponent<BoxCollider>();
        if (c == null) return;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0.2f, 0.4f, 1f, 0.25f);
        Gizmos.DrawCube(c.center, c.size);
    }
}