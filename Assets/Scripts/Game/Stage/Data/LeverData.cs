using System;
using ChronowalkGame.Game.Stage.Objects.Definitions;
using UnityEngine;

namespace ChronowalkGame.Game.Stage.Data
{
    [Serializable]
    public class LeverData
    {
        public LeverDefinition Definition;
        public Vector2Int Position;
        public Vector2Int LinkedDoorPosition;
    }
}
