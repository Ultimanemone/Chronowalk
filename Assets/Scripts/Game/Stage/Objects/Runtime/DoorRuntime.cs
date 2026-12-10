using UnityEngine;
using ChronowalkGame.Game.Stage.Contracts;

namespace ChronowalkGame.Game.Stage.Objects.Runtime
{
    public class DoorRuntime : MonoBehaviour,
        IActorBlocker,
        IObjectEntryRule,
        IStateful
    {
        public bool IsOpen { get; private set; }
        public bool AllowsObjectEntry => IsOpen;

        public bool BlocksMovement(Transform actor)
        {
            return !IsOpen;
        }

        public void Toggle()
        {
            IsOpen = !IsOpen;
        }

        public object CaptureRoomState()
        {
            return IsOpen;
        }

        public void RestoreRoomState(object state)
        {
            if (state is bool isOpen)
                IsOpen = isOpen;
        }
    }
}
