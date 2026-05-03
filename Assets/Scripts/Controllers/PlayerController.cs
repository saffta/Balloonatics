using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public PlayerModel _playerModel;
    //public PuckUIViewModel _puckUIViewModel;
    public PuckObjectController _puckObjectController;

    private readonly List<Puck> _spawnedPucks = new();

    // Awake is called when the script instance is being loaded
    private void Awake()
    {
        if (_puckObjectController == null)
        {
            Debug.Log("Puck Object Controller not set on the PlayerController, so finding one in the scene");
            _puckObjectController = FindAnyObjectByType<PuckObjectController>();
        }

        if (_playerModel.Pucks.Count > 0 && _playerModel.Pucks.Count < 3)
        {
            // Not enough pucks, clone the first to fill out the List
            while(_playerModel.Pucks.Count < 3)
            {
                Debug.Log("Only " + _playerModel.Pucks.Count + " PuckModels in PlayerModel, so adding another");
                _playerModel.Pucks.Add(new PuckModel(_playerModel.Pucks[0]));
            }
        }
    }

    public void SpawnPucks(Vector3[] startingPositions)
    {
        int pucks = Mathf.Min(_playerModel.Pucks.Count, startingPositions.Length);
        //Debug.Log("Spawning " + pucks + " pucks. " + _playerModel.Pucks.Count + " " + startingPositions.Length);
        for (var i = 0; i < pucks; i++)
        {
            _playerModel.Pucks[i].Position = startingPositions[i];
        }

        if (_spawnedPucks.Count != 0)
        {
            // TODO: Clean up previous pucks. push this into PuckObjectController?
        }

        foreach (var puckModel in _playerModel.Pucks)
        {
            var puck = Instantiate(puckModel.PuckPrefab, puckModel.Position, Quaternion.identity);
            puck.PuckModel = puckModel;
            _spawnedPucks.Add(puck);
            AddPuckToObjectController(puck);
        }
    }

    protected virtual void AddPuckToObjectController(Puck puck)
    {
        _puckObjectController.AddPuckFromPlayer(puck);
    }
}
