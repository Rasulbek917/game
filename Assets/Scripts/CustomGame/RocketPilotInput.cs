using UnityEngine;

namespace OrbitalFrontier
{
    // Butlchr17/Unity_Rocket_Sim dagi W/S va A/D yo'nalish boshqaruvi
    // mavjud yoqilg'i va SI fizikasiga moslashtirildi.
    public sealed class RocketPilotInput : MonoBehaviour
    {
        public RocketController rocket;
        public float turnDegreesPerSecond = 2f;

        void FixedUpdate()
        {
            if (rocket == null || rocket.Altitude < 100f) return;
            float pitch = 0;
            if (Input.GetKey(KeyCode.W)) pitch += 1;
            if (Input.GetKey(KeyCode.S)) pitch -= 1;
            float yaw = Input.GetAxis("Horizontal");
            rocket.pilotPitch = Mathf.Clamp(rocket.pilotPitch + pitch * turnDegreesPerSecond * Time.fixedDeltaTime, -15f, 15f);
            rocket.pilotYaw = Mathf.Clamp(rocket.pilotYaw + yaw * turnDegreesPerSecond * Time.fixedDeltaTime, -35f, 35f);
        }
    }
}
