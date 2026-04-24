using UnityEngine;

public class PuckObjectController : MonoBehaviour
{
    public GameObject _puckPrefab;
    public PuckUIController _puckUIController;

    public float _puckVelocityScale;

    public GameObject[] _pucks;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        AddPuckUIs();
    }

    private void AddPuckUIs()
    {
        foreach (var puck in _pucks)
        {
            _puckUIController.AddPuck(puck);
        }
    }

    public void LaunchPucks()
    {
        _puckUIController.HidePuckUIs();
        foreach (var puck in _pucks)
        {
            var puckId = puck.GetEntityId();
            var direction = _puckUIController.GetPuckAimDirection(puckId);
            var force = _puckUIController.GetPuckAimForce(puckId);

            Debug.Log("Launch puck " + direction.value.angle + " " + force);
            var q = Quaternion.AngleAxis(direction.value.angle.value, Vector3.forward);
            Vector3 forwardVector = q * Vector3.forward;
            var forceVector = forwardVector * force;
            puck.GetComponentInChildren<Rigidbody>().AddForce(forceVector);
        }
    }
}
