using System;
using System.ComponentModel;
using UnityEngine;

/// <summary>
/// Types of effects from the puck running into the thing.
/// </summary>
[Serializable]
[DefaultValue(PlayerEffects.None)]
public enum PlayerEffects
{
    None,
    /// <summary>
    /// Associate value is amount of damage taken by running into this. Positive Integer
    /// </summary>
    Damage,
    /// <summary>
    /// Associated value is the amount of speed puck retains after hit. Float 0-1
    /// Will override the physics material, probably?
    /// </summary>
    Bounce,
}
