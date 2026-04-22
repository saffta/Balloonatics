using UnityEngine;

public class PuckObjectController : MonoBehaviour
{
    public GameObject puckPrefab;
    public PuckUIController puckUIController;

    public GameObject[] pucks;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var puck in pucks)
        {
            puckUIController.AddPuck(puck);
        }
    }
}
