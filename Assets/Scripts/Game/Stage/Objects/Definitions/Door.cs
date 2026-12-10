using UnityEngine;

namespace ChronowalkGame.Game.Stage.Objects.Definitions
{
    [CreateAssetMenu(fileName = "Door", menuName = "Chronowalk/Objects/Door")]
    public class Door : StageObjectDefinition
    {
        public override RoomObjectType ObjectType => RoomObjectType.Door;
    }
}