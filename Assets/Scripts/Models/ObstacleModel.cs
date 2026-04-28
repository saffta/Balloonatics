using UnityEngine;

public class ObstacleModel : MonoBehaviour
{
    /// <summary>
    /// Spawn location of this obstacle
    /// </summary>
    public Vector3 Location;
    /// <summary>
    /// Skin for the obstacle to override the base texture of the prefab (optional)
    /// </summary>
    public Texture Skin;
    /// <summary>
    /// Prefab for the obstacle. Should have collision but be immobile.
    /// </summary>
    public GameObject ObstaclePrefab;
}
