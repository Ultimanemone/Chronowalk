using System.Collections;
using ChronowalkGame.Core.Managers;
using ChronowalkGame.Game.Data;
using ChronowalkGame.Game.PlayerEntities;
using ChronowalkGame.Game.Stage;
using ChronowalkGame.Game.Stage.Contracts;
using ChronowalkGame.Game.Stage.Objects.Definitions;
using ChronowalkGame.Game.Stage.Tiles.Runtime;
using UnityEngine;

namespace ChronowalkGame.Game.Stage.Objects.Runtime
{
    public class StageObjectRuntime :
        MonoBehaviour,
        IActorBlocker,
        IPushable,
        ILaserBLocker,
        IDirectional,
        IStateful,
        IRuntimeInitializable<StageObjectRuntime.InitializationData>
    {
        public readonly struct InitializationData
        {
            public StageObjectDefinition Definition { get; }
            public Transform Root { get; }
            public bool CanBePushed { get; }
            public bool HasDirection { get; }
            public Direction Direction { get; }

            public InitializationData(
                StageObjectDefinition definition,
                Transform root,
                bool canBePushed,
                bool hasDirection,
                Direction direction)
            {
                Definition = definition;
                Root = root;
                CanBePushed = canBePushed;
                HasDirection = hasDirection;
                Direction = direction;
            }
        }

        private StageObjectDefinition definition;
        private Transform objectRoot;
        private BoxRuntime box;
        private DoorRuntime door;
        private bool canBePushed;

        public bool HasDirection { get; private set; }
        public Direction Direction { get; private set; }
        public bool IsMoving { get; private set; }
        public bool IsRestingOnTrap { get; private set; }
        public bool CanActorsPassThrough => IsRestingOnTrap || (door != null && door.IsOpen);
        public bool AllowsObjectEntry => door != null && door.AllowsObjectEntry;
        public bool CanBePushed => definition != null &&
                                   canBePushed &&
                                   !IsRestingOnTrap &&
                                   definition.ObjectType != RoomObjectType.Door;
        public bool BlocksLaser => definition != null && definition.BlocksLaser;
        public GameObject ObjectGameObject => objectRoot != null ? objectRoot.gameObject : gameObject;

        public void Initialize(InitializationData initializationData)
        {
            definition = initializationData.Definition;
            objectRoot = initializationData.Root != null ? initializationData.Root : transform;
            canBePushed = initializationData.CanBePushed;
            HasDirection = initializationData.HasDirection;
            Direction = initializationData.Direction;
            box = GetComponentInChildren<BoxRuntime>(true);
            door = GetComponentInChildren<DoorRuntime>(true);
        }

        public bool BlocksMovement(Transform actor)
        {
            return !CanActorsPassThrough;
        }

        public bool CanPush(Vector2Int direction, Transform actor, GridManager stageGrid)
        {
            if (definition == null || !CanBePushed ||
                stageGrid == null || !DirectionUtils.TryGetDirection(direction, out _))
                return false;

            Vector2Int targetCell = stageGrid.WorldToCell(objectRoot.position) + direction;
            return stageGrid.CanObjectEnter(targetCell, this);
        }

        public bool TryPush(Vector2Int direction, Transform actor, GridManager stageGrid)
        {
            if (!CanPush(direction, actor, stageGrid))
                return false;

            Vector2Int targetCell = stageGrid.WorldToCell(objectRoot.position) + direction;
            if (stageGrid.TryGetTrap(targetCell, out TrapRuntime trap))
            {
                HandleTrapInteraction(trap);
                return true;
            }

            Vector3 targetPosition = stageGrid.CellToWorld(targetCell);
            targetPosition.z = objectRoot.position.z;
            objectRoot.position = targetPosition;
            return true;
        }

        public IEnumerator AnimatePushTo(Vector2Int targetCell, GridManager stageGrid)
        {
            if (objectRoot == null || stageGrid == null)
                yield break;

            Vector3 start = objectRoot.position;
            Vector3 destination = stageGrid.CellToWorld(targetCell);
            destination.z = start.z;
            float duration = GameSettings.Instance.MovementDelay;
            float elapsed = 0f;
            IsMoving = true;

            try
            {
                while (elapsed < duration)
                {
                    elapsed += Time.deltaTime;
                    objectRoot.position = Vector3.Lerp(
                        start,
                        destination,
                        Mathf.Clamp01(elapsed / duration));
                    yield return null;
                }

                objectRoot.position = destination;
                if (stageGrid.TryGetTrap(targetCell, out TrapRuntime trap))
                {
                    HandleTrapInteraction(trap);
                }
            }
            finally
            {
                IsMoving = false;
            }
        }

        private void RemoveFromRoom()
        {
            objectRoot.gameObject.SetActive(false);
        }

        public object CaptureRoomState()
        {
            return IsRestingOnTrap;
        }

        public void RestoreRoomState(object state)
        {
            if (state is bool isRestingOnTrap)
                IsRestingOnTrap = isRestingOnTrap;
        }

        private void HandleTrapInteraction(TrapRuntime trap)
        {
            if (box == null)
            {
                RemoveFromRoom();
                return;
            }

            IsRestingOnTrap = true;
            if (trap.IsFillableHole)
                trap.FillWithBox(box);
            box.PlayTrapInteractionAnimation();
        }
    }
}
