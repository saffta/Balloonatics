using System;
using UnityEngine;

[Serializable]
public class WallModel
{
    /// <summary>
    /// Spawn location of this wall
    /// </summary>
    public Vector3 Location;
    /// <summary>
    /// Scale of the wall based on the prefab
    /// </summary>
    public Vector3 Scale;
    /// <summary>
    /// Rotation of the wall
    /// </summary>
    public Vector3 Rotation;
    /// <summary>
    /// Skin for the wall to override the base texture of the prefab (optional)
    /// </summary>
    public Texture Skin;
    /// <summary>
    /// Prefab for the wall. Should have collision but be immobile.
    /// </summary>
    public GameObject WallPrefab;
}
