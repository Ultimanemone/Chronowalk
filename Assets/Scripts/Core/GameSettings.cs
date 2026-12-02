using System;
using UnityEngine;

namespace ChronowalkGame.Core.Managers
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Chronowalk/Game Settings")]
    public class GameSettings : ScriptableObject
    {
        private const string ResourcePath = "GameSettings";
        private static GameSettings instance;

        [SerializeField, Min(0.01f)] private float movementDelay = 0.2f;

        public static GameSettings Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Resources.Load<GameSettings>(ResourcePath);
                    if (instance == null)
                        throw new InvalidOperationException(
                            $"Required GameSettings asset was not found at Resources/{ResourcePath}.");
                }

                return instance;
            }
        }

        public float MovementDelay => movementDelay;

        private void OnValidate()
        {
            movementDelay = Mathf.Max(0.01f, movementDelay);
        }
    }
}
