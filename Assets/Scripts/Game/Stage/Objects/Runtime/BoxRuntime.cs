using UnityEngine;
using ChronowalkGame.Game.Stage.Contracts;

namespace ChronowalkGame.Game.Stage.Objects.Runtime
{
    public class BoxRuntime : MonoBehaviour, IStateful, IRuntimeInitializable<Transform>
    {
        private const int TurretHitsToBreak = 2;

        private Transform tileRoot;
        private Animator animator;
        private int turretHitsRemaining = TurretHitsToBreak;

        public int TurretHitsRemaining => turretHitsRemaining;

        public void Initialize(Transform root)
        {
            tileRoot = root != null ? root : transform;
            animator = GetComponentInChildren<Animator>(true);
            turretHitsRemaining = TurretHitsToBreak;
        }

        public void HitByTurret()
        {
            if (turretHitsRemaining <= 0)
                return;

            turretHitsRemaining--;
            if (turretHitsRemaining == 0)
                RemoveFromRoom();
        }

        public object CaptureRoomState()
        {
            return turretHitsRemaining;
        }

        public void RestoreRoomState(object state)
        {
            if (state is int hitsRemaining)
                turretHitsRemaining = hitsRemaining;
        }

        public void PlayTrapInteractionAnimation()
        {
            if (animator == null || animator.runtimeAnimatorController == null)
                return;

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip != null && clip.name == "TrapInteract")
                {
                    animator.Play("TrapInteract", 0, 0f);
                    return;
                }
            }
        }

        public void RemoveFromRoom()
        {
            Transform root = tileRoot != null ? tileRoot : transform;
            root.gameObject.SetActive(false);
        }
    }
}
