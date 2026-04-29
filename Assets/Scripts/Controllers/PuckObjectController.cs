using System.Collections.Generic;
using UnityEngine;

public class PuckObjectController : MonoBehaviour
{
    public PuckUIViewModel _puckUIViewModel;

    public float _puckVelocityScale;

    private readonly List<GameObject> _pucks = new();

    public void AddPuckFromPlayer(GameObject puck)
    {
        _pucks.Add(puck);
    }

    public void AllPlayerPucksAdded()
    {
        AddPuckUIs();
    }

    private void AddPuckUIs()
    {
        foreach (var puck in _pucks)
        {
            _puckUIViewModel.AddPuck(puck);
        }
    }

    public void LaunchPucks()
    {
        _puckUIViewModel.HidePuckUIs();
        foreach (var puck in _pucks)
        {
            var puckId = puck.GetEntityId();
            var direction = _puckUIViewModel.GetPuckAimDirection(puckId);
            var force = _puckUIViewModel.GetPuckAimForce(puckId) * _puckVelocityScale;

            // Since the arrow angle is based on the arrow pointing right but extending left, the angle needs to be spun
            //var q = Quaternion.AngleAxis(direction.value.angle.value + 180, Vector3.down);
            // TODO: flip the angle around based on puck.Arrow.ForceVector
            var q = Quaternion.AngleAxis(direction, Vector3.up);
            Vector3 forwardVector = q * Vector3.right;
            var forceVector = forwardVector * force;
            //Debug.Log("Launch puck from " + puck.transform.position + " at " + direction + " with force of " + force + " => " + forwardVector + " " + forceVector);
            puck.GetComponentInChildren<Rigidbody>().AddForce(forceVector);
        }
    }
}
