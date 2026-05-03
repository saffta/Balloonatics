using System;
using UnityEngine;

[Serializable]
public class PuckModel
{
    /// <summary>
    /// Current health of the puck
    /// </summary>
    public int Health = 100;
    /// <summary>
    /// How much damage the puck inflicts when it hits something
    /// </summary>
    public int FightForce;
    /// <summary>
    /// Individual friction coeffictient of this puck. Combines with <see cref="LevelModel.Friction"/>
    /// </summary>
    public float Friction = 0.05f;
    /// <summary>
    /// Current position of the puck. Updated after launch is resolved
    /// </summary>
    public Vector3 Position;
    /// <summary>
    /// Angle of the aiming force <see cref="AimForce"/> around the y-axis.
    /// </summary>
    public float AimAngle;
    /// <summary>
    /// Magnitude of the aim arrow in the direction of <see cref="AimAngle"/>
    /// </summary>
    public float AimForce;
    /// <summary>
    /// Prefab used to instanitate this puck. Should have a RigidBody that isn't effected by gravity
    /// </summary>
    public Puck PuckPrefab;

    /// <summary>
    /// Copy constructor. NOTE: Needs to be manually updated if any additional class variables are added.
    /// </summary>
    /// <param name="modelToCopy"></param>
    public PuckModel(PuckModel modelToCopy)
    {
        Health = modelToCopy.Health;
        FightForce = modelToCopy.FightForce;
        Friction = modelToCopy.Friction;
        Position = modelToCopy.Position;
        AimAngle = modelToCopy.AimAngle;
        AimForce = modelToCopy.AimForce;
        PuckPrefab = modelToCopy.PuckPrefab;
    }
}
