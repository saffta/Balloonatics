using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PuckObjectController : MonoBehaviour
{
    public PuckUIViewModel _puckUIViewModel;
    public GameUIViewModel _gameUIViewModel;

    public float _puckVelocityScale;

    private readonly List<Puck> _pucks = new();

    // Awake is called when the script instance is being loaded
    private void Awake()
    {
        if (_puckUIViewModel == null)
        {
            Debug.Log("Puck UI View Model not set in PuckObjectController, so finding one in the scene");
            _puckUIViewModel = FindAnyObjectByType<PuckUIViewModel>();
        }
        if (_gameUIViewModel == null)
        {
            Debug.Log("Game UI View Model not set in PuckObjectController, so finding one in the scene");
            _gameUIViewModel = FindAnyObjectByType<GameUIViewModel>();
        }
    }

    public void AddPuckFromPlayer(Puck puck)
    {
        AddPuck(puck);
    }

    public void AddPuckFromCPU(Puck puck)
    {
        AddPuck(puck, false);
    }

    private void AddPuck(Puck puck, bool fromPlayer = true)
    {
        var puckIndex = _pucks.Count;
        _pucks.Add(puck);
        if (fromPlayer)
        {
            _puckUIViewModel.AddPuck(puck);
        }
        else
        {
            _puckUIViewModel.AddOpponentPuck(puck);
        }
        _gameUIViewModel.UpdatePuckHealth(puckIndex, puck.PuckModel.Health);
        puck.OnPuckCollision += Puck_OnPuckCollision;
    }

    private void Puck_OnPuckCollision(Puck puck, Collision obj)
    {
        var puckIndex = _pucks.IndexOf(puck);
        // TODO: sort out what kind of thing it hit.
        if (obj.gameObject.TryGetComponent<Puck>(out var hitPuck))
        {
            // Ran into another puck.
            puck.PuckModel.Health -= hitPuck.PuckModel.FightForce;
            //Debug.Log(puck.name + " ran into another puck. Health now: " + puck.PuckModel.Health);
            _gameUIViewModel.UpdatePuckHealth(puckIndex, puck.PuckModel.Health);
        }
        else
        {
            var hitWall = obj.gameObject.GetComponentInParent<Wall>();
            if (hitWall != null && hitWall.WallModel.Effect == PlayerEffects.Damage)
            {
                puck.PuckModel.Health -= (int)hitWall.WallModel.EffectMagnitude;
                //Debug.Log(puck.name + " ran into a wall. Health now: " + puck.PuckModel.Health);
                _gameUIViewModel.UpdatePuckHealth(puckIndex, puck.PuckModel.Health);
            }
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
