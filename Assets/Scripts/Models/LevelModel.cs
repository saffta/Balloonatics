using System;
using UnityEngine;

[Serializable]
public class LevelModel
{
    /// <summary>
    /// Collection of spawn points for player 1. Should be 3 of them.
    /// </summary>
    public Vector3[] Player1StartingPositions;
    /// <summary>
    /// Collection of spawn points for player 2. Should be 3 of them.
    /// </summary>
    public Vector3[] Player2StartingPositions;
    /// <summary>
    /// Texture for the floor of the arena.
    /// </summary>
    public Texture FloorSkin;
    /// <summary>
    /// Friction coefficient of the floor. Combines with <see cref="PuckModel.Friction"/>
    /// </summary>
    public float Friction = 0.05f;
    /// <summary>
    /// Collection of walls surrounding the arena (optional)
    /// </summary>
    public WallModel[] Walls;
    /// <summary>
    /// Collection of obstacles in the arena (optional)
    /// </summary>
    public ObstacleModel[] Obstacles;
}
