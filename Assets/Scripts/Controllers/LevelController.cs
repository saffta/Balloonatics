using UnityEngine;

public class LevelController : MonoBehaviour
{
    [SerializeField]
    public LevelModel _levelModel;
    public PlayerController _player1Controller;
    public PlayerController _player2Controller;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (_player1Controller == null)
        {
            Debug.Log("No Player Controller set, so finding one in the scene");
            _player1Controller = FindAnyObjectByType<PlayerController>();
            if (_player1Controller == null)
            {
                Debug.LogError("There was no Player Controller in the scene either. LevelController cannot function");
                return;
            }
        }

        _player1Controller.SpawnPucks(_levelModel.Player1StartingPositions);

        if (_player2Controller != null)
        {
            // TODO: No second player set, so make a CPU one.
            _player2Controller.SpawnPucks(_levelModel.Player2StartingPositions);
        }

        foreach (var wallModel in _levelModel.Walls)
        {
            var wall = Instantiate(wallModel.WallPrefab, wallModel.Location, Quaternion.Euler(wallModel.Rotation));
            wall.WallModel = wallModel;
            //wall.transform.SetPositionAndRotation(wallModel.Location, Quaternion.Euler(wallModel.Rotation));
            wall.transform.localScale = wallModel.Scale;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
