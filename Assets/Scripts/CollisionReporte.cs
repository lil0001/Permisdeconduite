using System;
using UnityEngine;

public class CollisionReporter : MonoBehaviour
{
    public event Action<Collision> Hit;

    void OnCollisionEnter(Collision collision)
    {
        Hit?.Invoke(collision);
    }
}