using System;
using System.Collections.Generic;
using ChronowalkGame.Game.Data;
using ChronowalkGame.Game.PlayerEntities;
using ChronowalkGame.Game.Stage.Contracts;
using ChronowalkGame.Game.Stage.Objects.Runtime;
using UnityEngine;

namespace ChronowalkGame.Game.Stage
{
    public static class RoomActionResolver
    {
        public static bool CanMove(Vector2Int direction, Transform actor, GridManager grid)
        {
            if (actor == null || grid == null || !DirectionUtils.TryGetDirection(direction, out _))
                return false;

            Vector2Int targetCell = grid.WorldToCell(actor.position) + direction;
            if (grid.TryGetPushable(targetCell, out _))
                return CanPushChain(targetCell, direction, actor, grid, out _) &&
                       grid.IsWalkableIgnoringRoomObject(targetCell, actor);

            return grid.IsWalkable(targetCell, actor);
        }

        public static bool CanInteractAt(Transform actor, GridManager grid)
        {
            if (actor == null || grid == null)
                return false;

            Vector2Int cell = grid.WorldToCell(actor.position);
            return grid.TryGetLever(cell, out LeverRuntime lever) && lever.IsLinked;
        }

        public static bool ApplyAction(
            PlayerAction action,
            Transform actor,
            GridManager grid,
            Action<Direction> setFacing,
            out Vector3 moveDestination,
            out List<StageObjectRuntime> pushedObjects)
        {
            moveDestination = actor != null ? actor.position : Vector3.zero;
            pushedObjects = new List<StageObjectRuntime>();
            if (actor == null || grid == null || setFacing == null)
                return false;

            if (action.Type == ActionType.Move)
            {
                if (!DirectionUtils.TryGetDirection(action.Direction, out Direction direction) ||
                    !CanMove(action.Direction, actor, grid))
                    return false;

                setFacing(direction);
                Vector2Int targetCell = grid.WorldToCell(actor.position) + action.Direction;
                if (grid.TryGetPushable(targetCell, out _) &&
                    !CanPushChain(targetCell, action.Direction, actor, grid, out pushedObjects))
                    return false;

                moveDestination = grid.CellToWorld(targetCell);
                moveDestination.z = actor.position.z;
                return true;
            }

            if (action.Type == ActionType.Interact)
            {
                if (!CanInteractAt(actor, grid))
                    return false;

                Vector2Int targetCell = grid.WorldToCell(actor.position);
                if (grid.TryGetLever(targetCell, out LeverRuntime lever))
                    lever.Interact(actor);
            }

            return action.Type == ActionType.Interact || action.Type == ActionType.Wait;
        }

        private static bool CanPushChain(
            Vector2Int firstCell,
            Vector2Int direction,
            Transform actor,
            GridManager grid,
            out List<StageObjectRuntime> pushChain)
        {
            pushChain = new List<StageObjectRuntime>();
            Vector2Int cell = firstCell;

            while (grid.TryGetPushable(cell, out IPushable candidate))
            {
                if (!(candidate is StageObjectRuntime pushable) || !pushable.CanBePushed)
                    return false;

                pushChain.Add(pushable);
                cell += direction;
            }

            if (pushChain.Count == 0)
                return false;

            for (int i = 0; i < pushChain.Count; i++)
            {
                Vector2Int destination = grid.WorldToCell(pushChain[i].ObjectGameObject.transform.position) + direction;
                if (!grid.CanObjectEnter(destination, pushChain[i], pushChain))
                    return false;
            }

            return pushChain[pushChain.Count - 1].CanPush(direction, actor, grid);
        }
    }
}
