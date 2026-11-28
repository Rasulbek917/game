using UnityEngine;

namespace CustomGame
{
    public sealed class HDRPOptimizer : MonoBehaviour
    {
        public Transform viewer;
        public Renderer[] distantDetails;
        public Light[] distantLights;
        public float detailDistance = 100f;
        public float lightDistance = 70f;
        float nextCheck;

        void Update()
        {
            if (Time.time < nextCheck) return;
            nextCheck = Time.time + .5f;
            if (viewer == null && Camera.main != null) viewer = Camera.main.transform;
            if (viewer == null) return;
            float detailSquared = detailDistance * detailDistance;
            float lightSquared = lightDistance * lightDistance;
            if (distantDetails != null)
                foreach (Renderer item in distantDetails)
                    if (item != null) item.enabled = (item.transform.position - viewer.position).sqrMagnitude < detailSquared;
            if (distantLights != null)
                foreach (Light item in distantLights)
                    if (item != null) item.enabled = (item.transform.position - viewer.position).sqrMagnitude < lightSquared;
        }
    }
}
