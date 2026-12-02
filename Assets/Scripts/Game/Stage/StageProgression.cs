using System.Collections.Generic;
using UnityEngine;

namespace ChronowalkGame.Game.Stage
{
    [CreateAssetMenu(fileName = "NewStageProgression", menuName = "Chronowalk/Stage Progression")]
    public class StageProgression : ScriptableObject
    {
        [SerializeField] private List<LevelData> orderedStages = new List<LevelData>();

        public int Count => orderedStages == null ? 0 : orderedStages.Count;

        public bool TryGetStage(int index, out LevelData stage)
        {
            stage = null;
            if (orderedStages == null || index < 0 || index >= orderedStages.Count)
                return false;

            stage = orderedStages[index];
            return stage != null;
        }

        public bool TryGetNextStage(LevelData currentStage, out LevelData nextStage)
        {
            nextStage = null;
            if (currentStage == null || orderedStages == null)
                return false;

            int currentIndex = orderedStages.IndexOf(currentStage);
            int nextIndex = currentIndex + 1;
            if (currentIndex < 0 || nextIndex >= orderedStages.Count)
                return false;

            nextStage = orderedStages[nextIndex];
            return nextStage != null;
        }
    }
}
