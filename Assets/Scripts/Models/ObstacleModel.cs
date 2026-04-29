using System;
using UnityEngine;

[Serializable]
public class ObstacleModel
{
    /// <summary>
    /// Types of effects from the puck running into this obstacle.
    /// Just Damage for now
    /// </summary>
    public enum PlayerEffect
    {
        Damage,
    }

    /// <summary>
    /// Pair of <see cref="PlayerEffect"/> and amount.
    /// So for a Damage effect, the amount would be how much damage the puck would take from it
    /// </summary>
    public Tuple<PlayerEffect, float> Effect;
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
