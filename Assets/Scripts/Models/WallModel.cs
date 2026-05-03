using System;
using UnityEngine;

[Serializable]
public class WallModel
{
    /// <summary>
    /// <see cref="PlayerEffects"/> when hitting this wall
    /// </summary>
    public PlayerEffects Effect;
    /// <summary>
    /// Magnitude of the effect.
    /// So for a Damage effect, the amount would be how much damage the puck would take from it
    /// </summary>
    public float EffectMagnitude;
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
