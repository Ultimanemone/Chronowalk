using System;
using ChronowalkGame.Game.Stage.Tutorials;
using UnityEngine;

namespace ChronowalkGame.Game.Stage.Data
{
    [Serializable]
    public class TutorialData
    {
        public TutorialDefinition Definition;
        public Vector2Int Position;
    }
}
