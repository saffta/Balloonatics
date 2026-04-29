using System;
using System.Collections.Generic;

[Serializable]
public class PlayerModel
{
    /// <summary>
    /// ID for the player? /shrug
    /// </summary>
    public string PlayerID;
    /// <summary>
    /// Collection of the puck models for this player. Should be 3 of them.
    /// Only really needs <see cref="PuckModel.PuckPrefab"/> populated. There are defaults for
    /// <see cref="PuckModel.Health"/> and <see cref="PuckModel.Friction"/>, and the remaining
    /// will be populated by the <see cref="LevelModel"/> or gameplay.
    /// </summary>
    public List<PuckModel> Pucks;
}
