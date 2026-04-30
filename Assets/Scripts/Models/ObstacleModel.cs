using System;
using UnityEngine;

[Serializable]
public class ObstacleModel
{
    /// <summary>
    /// Types of effects from the puck running into this obstacle.
    /// Just Damage for now
    /// </summary>
    [Serializable]
    public enum PlayerEffect
    {
        Damage,
    }

    /// <summary>
    /// <see cref="PlayerEffect"/> when hitting this obstacle
    /// </summary>
    public PlayerEffect Effect;
    /// <summary>
    /// So for a Damage effect, the amount would be how much damage the puck would take from it
    /// </summary>
    public float EffectMagnitude;
    /// <summary>
    /// Spawn location of this obstacle
    /// </summary>
    public Vector3 Location;
    /// <summary>
    /// Scale of the obstacle based on the prefab
    /// </summary>
    public Vector3 Scale;
    /// <summary>
    /// Rotation of the obstacle
    /// </summary>
    public Vector3 Rotation;
    /// <summary>
    /// Skin for the obstacle to override the base texture of the prefab (optional)
    /// </summary>
    public Texture Skin;
    /// <summary>
    /// Prefab for the obstacle. Should have collision but be immobile.
    /// </summary>
    public GameObject ObstaclePrefab;
}
