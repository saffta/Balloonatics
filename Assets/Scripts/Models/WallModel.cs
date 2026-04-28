using UnityEngine;

public class WallModel : MonoBehaviour
{
    /// <summary>
    /// Spawn location of this wall
    /// </summary>
    public Vector3 Location;
    /// <summary>
    /// Skin for the wall to override the base texture of the prefab (optional)
    /// </summary>
    public Texture Skin;
    /// <summary>
    /// Prefab for the wall. Should have collision but be immobile.
    /// </summary>
    public GameObject WallPrefab;
}
