using System.Collections;
using ChronowalkGame.Core.Managers;
using ChronowalkGame.Game.Data;
using UnityEngine;

namespace ChronowalkGame.Game.PlayerEntities
{
    public class ActorAnimation : MonoBehaviour
    {
        [SerializeField] private Transform actorRoot;
        [SerializeField] private Animator animator;
        [SerializeField, Min(0.01f)] private float animationSpeedMultiplier = 1f;

        private float baseAnimatorSpeed = 1f;

        private void Awake()
        {
            if (animator == null)
                animator = GetComponent<Animator>();
            if (actorRoot == null)
                actorRoot = transform.parent != null ? transform.parent : transform;
            if (animator != null)
                baseAnimatorSpeed = animator.speed;
        }

        public void Configure(Transform root)
        {
            actorRoot = root != null ? root : transform;
            if (animator == null)
            {
                animator = GetComponent<Animator>();
                if (animator != null)
                    baseAnimatorSpeed = animator.speed;
            }
        }

        public void SetIdle(Direction direction)
        {
            if (animator == null || !animator.isActiveAndEnabled)
                return;

            ApplyAnimationSpeed();
            PlayState($"Idle{direction}");
        }

        public IEnumerator MoveTo(Vector3 destination, Direction direction)
        {
            if (actorRoot == null)
            {
                Debug.LogError("ActorAnimation requires an actor root transform.", this);
                yield break;
            }

            Vector3 start = actorRoot.position;
            if ((destination - start).sqrMagnitude <= Mathf.Epsilon)
            {
                actorRoot.position = destination;
                SetIdle(direction);
                yield break;
            }

            float duration = GameSettings.Instance.MovementDelay;
            string moveStateName = $"Walk{direction}";
            int moveState = Animator.StringToHash($"Base Layer.{moveStateName}");
            bool canPlayAnimation = animator != null && animator.isActiveAndEnabled &&
                                    animator.HasState(0, moveState);
            if (!canPlayAnimation)
            {
                Debug.LogError($"Animator is missing the Walk{direction} state.", this);
            }
            else
            {
                ApplyAnimationSpeed();
                animator.Play(moveState, 0, 0f);
                animator.Update(0f);
                if (!ApplyMovementAnimationSpeed(duration))
                    Debug.LogError($"Animator has no usable clip for the {moveStateName} state.", this);
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                actorRoot.position = Vector3.Lerp(start, destination, Mathf.Clamp01(elapsed / duration));
                yield return null;
            }

            actorRoot.position = destination;
            SetIdle(direction);
        }

        public void Interrupt(Direction idleDirection)
        {
            SetIdle(idleDirection);
        }

        private void PlayState(string stateName)
        {
            int stateHash = Animator.StringToHash($"Base Layer.{stateName}");
            if (!animator.HasState(0, stateHash))
            {
                Debug.LogError($"Animator is missing the {stateName} state.", this);
                return;
            }

            animator.Play(stateHash, 0, 0f);
            animator.Update(0f);
        }

        private void ApplyAnimationSpeed()
        {
            if (animator != null)
                animator.speed = baseAnimatorSpeed * animationSpeedMultiplier;
        }

        private bool ApplyMovementAnimationSpeed(float movementDuration)
        {
            AnimatorClipInfo[] clipInfos = animator.GetCurrentAnimatorClipInfo(0);
            float weightedClipDuration = 0f;
            float totalWeight = 0f;
            foreach (AnimatorClipInfo clipInfo in clipInfos)
            {
                if (clipInfo.clip == null || clipInfo.weight <= 0f)
                    continue;

                weightedClipDuration += clipInfo.clip.length * clipInfo.weight;
                totalWeight += clipInfo.weight;
            }

            if (totalWeight <= 0f || weightedClipDuration <= 0f || movementDuration <= 0f)
                return false;

            float clipDuration = weightedClipDuration / totalWeight;
            float scaledSpeed = clipDuration / movementDuration;
            if (float.IsNaN(scaledSpeed) || float.IsInfinity(scaledSpeed) || scaledSpeed <= 0f)
                return false;

            animator.speed = scaledSpeed;
            return true;
        }
    }
}
