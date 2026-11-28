using UnityEngine;

namespace OrbitalFrontier
{
    public sealed class CosmodromeSky : MonoBehaviour
    {
        public RocketController rocket;
        public Light sun;
        Camera view;

        void Awake() { view = GetComponent<Camera>(); }

        void LateUpdate()
        {
            if (rocket == null || view == null) return;
            float height = rocket.Altitude;
            float space = Mathf.Clamp01((height - 12000f) / 65000f);
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Color.Lerp(new Color(.17f, .33f, .55f), new Color(.005f, .008f, .025f), space);
            RenderSettings.ambientLight = Color.Lerp(new Color(.42f, .48f, .55f), new Color(.04f, .05f, .08f), space);
            if (sun != null) sun.intensity = Mathf.Lerp(1.5f, .35f, space);
        }
    }
}
