using ChronowalkGame.Game.Stage.Data;
using UnityEngine;

namespace ChronowalkGame.Game.Stage.Tutorials
{
    [CreateAssetMenu(fileName = "Tutorial", menuName = "Chronowalk/Tutorials/Tutorial")]
    public class TutorialDefinition : StageElement
    {
        [SerializeField, Min(0.0001f)] private float worldCanvasScale = 0.001f;
        [SerializeField, Min(0f)] private float worldDepthOffset = 0.2f;

        public float WorldCanvasScale => worldCanvasScale;
        public float WorldDepthOffset => worldDepthOffset;

        public void ConfigureWorldSpace(GameObject instance, Camera worldCamera)
        {
            if (instance == null)
                return;

            Canvas[] canvases = instance.GetComponentsInChildren<Canvas>(true);
            bool convertedCanvas = false;
            foreach (Canvas canvas in canvases)
            {
                if (canvas.renderMode != RenderMode.WorldSpace)
                    convertedCanvas = true;

                canvas.renderMode = RenderMode.WorldSpace;
                if (worldCamera != null)
                    canvas.worldCamera = worldCamera;
            }

            if (!convertedCanvas)
                return;

            instance.transform.localScale = Vector3.one * worldCanvasScale;
            if (worldCamera != null)
                instance.transform.rotation = Quaternion.LookRotation(
                    -worldCamera.transform.forward,
                    worldCamera.transform.up);
        }

        private void OnValidate()
        {
            worldCanvasScale = Mathf.Max(0.0001f, worldCanvasScale);
        }
    }
}
