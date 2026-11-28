using UnityEngine;

namespace CustomGame
{
    public sealed class SpaceOrbitController : MonoBehaviour
    {
        public OrbitalFrontier.RocketController rocket;
        public Renderer earth;
        public GameObject stars;
        public GameObject spaceBackdrop;
        public Light sunlight;
        Camera view;

        void Awake() { view = GetComponent<Camera>(); }

        void LateUpdate()
        {
            if (rocket == null || view == null) return;
            float blend = Mathf.Clamp01((rocket.Altitude - 15000f) / 65000f);
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Color.Lerp(new Color(.25f, .44f, .68f), new Color(.003f, .006f, .025f), blend);
            RenderSettings.ambientLight = Color.Lerp(new Color(.5f, .53f, .58f), new Color(.07f, .08f, .12f), blend);
            if (sunlight != null) sunlight.intensity = Mathf.Lerp(2f, .7f, blend);
            if (earth != null) earth.enabled = blend > .75f;
            if (stars != null) stars.SetActive(blend > .25f);
            if (spaceBackdrop != null) spaceBackdrop.SetActive(blend > .75f);
        }
    }
}
