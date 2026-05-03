using System;
using UnityEngine;

public class Puck : MonoBehaviour
{
    public PuckModel PuckModel;
    public event Action<Puck, Collision> OnPuckCollision;
    public void OnCollisionEnter(Collision collision)
    {
        OnPuckCollision?.Invoke(this, collision);
    }

    private void OnDestroy()
    {
        OnPuckCollision = null;
    }
}
