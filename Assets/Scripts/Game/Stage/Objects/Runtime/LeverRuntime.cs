using ChronowalkGame.Game.Stage.Contracts;
using UnityEngine;

namespace ChronowalkGame.Game.Stage.Objects.Runtime
{
    public class LeverRuntime : MonoBehaviour, IInteractable
    {
        private DoorRuntime linkedDoor;

        public bool IsLinked => linkedDoor != null;

        public void Initialize(DoorRuntime door)
        {
            linkedDoor = door;
        }

        public void Interact(Transform actor)
        {
            if (linkedDoor != null)
                linkedDoor.Toggle();
        }
    }
}
