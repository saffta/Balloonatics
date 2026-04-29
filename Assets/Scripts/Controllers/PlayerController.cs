using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public PlayerModel _playerModel;
    public PuckUIViewModel _puckUIViewModel;
    public PuckObjectController _puckObjectController;

    private readonly List<GameObject> _spawnedPucks = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (_puckUIViewModel == null)
        {
            Debug.Log("Puck UI View Model not set, so finding one in the scene");
            _puckUIViewModel = FindAnyObjectByType<PuckUIViewModel>();
        }
        if (_puckObjectController == null)
        {
            Debug.Log("Puck Object Controller not set, so finding one in the scene");
            _puckObjectController = FindAnyObjectByType<PuckObjectController>();
        }

        if (_playerModel.Pucks.Count > 0 && _playerModel.Pucks.Count < 3)
        {
            // Not enough pucks, clone the first to fill out the List
            while(_playerModel.Pucks.Count < 3)
            {
                _playerModel.Pucks.Add(new PuckModel(_playerModel.Pucks[0]));
                Debug.Log("Added another puck to player controller");
            }
        }
    }

    public void SpawnPucks(Vector3[] startingPositions)
    {
        int pucks = Mathf.Min(_playerModel.Pucks.Count, startingPositions.Length);
        Debug.Log("Spawning " + pucks + " pucks. " + _playerModel.Pucks.Count + " " + startingPositions.Length);
        for (var i = 0; i < pucks; i++)
        {
            _playerModel.Pucks[i].Position = startingPositions[i];
        }

        if (_spawnedPucks.Count != 0)
        {
            // TODO: Clean up previous pucks
        }

        foreach (var puckModel in _playerModel.Pucks)
        {
            var puck = Instantiate(puckModel.PuckPrefab, puckModel.Position, Quaternion.identity);
            _puckUIViewModel.AddPuck(puck);
            _spawnedPucks.Add(puck);
            _puckObjectController.AddPuckFromPlayer(puck);
        }
        _puckObjectController.AllPlayerPucksAdded();
    }

    // Update is called once per frame
    private void Update()
    {
        
    }
}
