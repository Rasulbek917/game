using System.Collections;
using TMPro;
using UnityEngine;

namespace OrbitalFrontier
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class RocketController : MonoBehaviour
    {
        public TMP_Text telemetryText;
        public TMP_Text countdownText;
        public ParticleSystem engineFlame;
        public ParticleSystem engineSmoke;
        public Camera chaseCamera;
        public AudioSource engineSound;
        public Transform swingArm;
        public bool requireStartKey;
        public float cameraTargetHeight = 5f;
        public float cameraDistance = 25f;
        [HideInInspector] public float pilotPitch;
        [HideInInspector] public float pilotYaw;

        [Header("SI birliklari: kg, N, m, s")]
        public float earthRadius = 6371000f;
        public double earthMu = 3.986004418e14;
        public float stageOneDryMass = 25000f;
        public float stageOneFuel = 240000f;
        public float stageTwoDryMass = 8000f;
        public float stageTwoFuel = 45000f;
        public float stageOneThrust = 6300000f;
        public float stageTwoThrust = 1100000f;
        public float stageOneFlow = 1850f;
        public float stageTwoFlow = 290f;
        public float dragCoefficientArea = 12f;

        Rigidbody body;
        Vector3 earthCenter;
        float stageOneRemaining;
        float stageTwoRemaining;
        float launchTime;
        bool started;
        bool secondStage;
        bool inSpace;
        bool orbitalSpeedReached;

        public float Altitude => Mathf.Max(0, Vector3.Distance(transform.position, earthCenter) - earthRadius);

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.useGravity = false;
            body.drag = 0;
            body.angularDrag = 0;
            body.constraints = RigidbodyConstraints.FreezeRotation;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            earthCenter = transform.position - Vector3.up * earthRadius;
            stageOneRemaining = stageOneFuel;
            stageTwoRemaining = stageTwoFuel;
            RefreshMass();
        }

        IEnumerator Start()
        {
            TMP_FontAsset uzbekFont = UzbekFont.Get();
            if (uzbekFont != null)
            {
                if (telemetryText != null) telemetryText.font = uzbekFont;
                if (countdownText != null) countdownText.font = uzbekFont;
            }
            if (engineSound != null)
            {
                const int sampleRate = 22050;
                float[] samples = new float[sampleRate];
                System.Random random = new System.Random(51);
                float rumble = 0;
                for (int i = 0; i < samples.Length; i++)
                {
                    rumble = rumble * .94f + ((float)random.NextDouble() * 2f - 1f) * .06f;
                    samples[i] = .22f * Mathf.Sin(2f * Mathf.PI * 55f * i / sampleRate) + rumble * .3f;
                }
                AudioClip clip = AudioClip.Create("Raketa dvigateli", samples.Length, 1, sampleRate, false);
                clip.SetData(samples, 0);
                engineSound.clip = clip;
                engineSound.loop = true;
                engineSound.playOnAwake = false;
                engineSound.volume = .35f;
            }
            if (requireStartKey)
            {
                if (countdownText != null) countdownText.text = "[SPACE] — RAKETANI UCHIRISH";
                while (!Input.GetKeyDown(KeyCode.Space)) yield return null;
            }
            if (countdownText != null) countdownText.text = "STARTGA TAYYORLANING";
            yield return new WaitForSeconds(1f);
            for (int i = 5; i >= 1; i--)
            {
                if (countdownText != null) countdownText.text = i.ToString();
                if (i == 3 && swingArm != null) StartCoroutine(RetractArm());
                yield return new WaitForSeconds(1f);
            }
            if (countdownText != null) countdownText.text = "START!";
            started = true;
            launchTime = Time.time;
            if (engineFlame != null) engineFlame.Play();
            if (engineSmoke != null) engineSmoke.Play();
            if (engineSound != null) engineSound.Play();
            yield return new WaitForSeconds(2f);
            if (countdownText != null) countdownText.text = "";
        }

        IEnumerator RetractArm()
        {
            Quaternion from = swingArm.localRotation;
            Quaternion to = from * Quaternion.Euler(0, -95, 0);
            float elapsed = 0;
            while (elapsed < 2f)
            {
                elapsed += Time.deltaTime;
                swingArm.localRotation = Quaternion.Slerp(from, to, Mathf.Clamp01(elapsed / 2f));
                yield return null;
            }
        }

        void FixedUpdate()
        {
            if (!started) return;
            float altitude = Altitude;
            Vector3 radial = transform.position - earthCenter;
            float radius = radial.magnitude;
            Vector3 up = radial / radius;
            Vector3 prograde = Vector3.Cross(Vector3.forward, up).normalized;
            float gravity = (float)(earthMu / ((double)radius * radius));
            Vector3 velocity = body.velocity;
            float density = 1.225f * Mathf.Exp(-altitude / 8500f);
            Vector3 dragForce = velocity.sqrMagnitude > 0.001f ? -velocity.normalized * (0.5f * density * velocity.sqrMagnitude * dragCoefficientArea) : Vector3.zero;

            float elapsed = Time.time - launchTime;
            float pitch = Mathf.Clamp((elapsed - 12f) * 0.8f + pilotPitch, 0f, 90f);
            Vector3 direction = up * Mathf.Cos(pitch * Mathf.Deg2Rad) +
                (Quaternion.AngleAxis(pilotYaw, up) * prograde) * Mathf.Sin(pitch * Mathf.Deg2Rad);
            transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);

            float thrust = 0;
            if (!secondStage && stageOneRemaining > 0)
            {
                float burn = Mathf.Min(stageOneRemaining, stageOneFlow * Time.fixedDeltaTime);
                stageOneRemaining -= burn;
                thrust = stageOneThrust * (burn / (stageOneFlow * Time.fixedDeltaTime));
                if (stageOneRemaining <= 0) { secondStage = true; RefreshMass(); }
            }
            else if (stageTwoRemaining > 0)
            {
                secondStage = true;
                float burn = Mathf.Min(stageTwoRemaining, stageTwoFlow * Time.fixedDeltaTime);
                stageTwoRemaining -= burn;
                thrust = stageTwoThrust * (burn / (stageTwoFlow * Time.fixedDeltaTime));
            }
            else
            {
                if (engineFlame != null && engineFlame.isPlaying) engineFlame.Stop();
                if (engineSound != null && engineSound.isPlaying) engineSound.Stop();
            }
            RefreshMass();
            body.AddForce(direction * thrust + dragForce - up * gravity * body.mass, ForceMode.Force);

            if (altitude >= 100000f) inSpace = true;
            float horizontalSpeed = Vector3.ProjectOnPlane(velocity, up).magnitude;
            float circularSpeed = Mathf.Sqrt((float)(earthMu / radius));
            if (inSpace && horizontalSpeed >= circularSpeed * .98f && Mathf.Abs(Vector3.Dot(velocity, up)) < 500f)
                orbitalSpeedReached = true;
        }

        void LateUpdate()
        {
            if (chaseCamera != null)
            {
                Vector3 desired = transform.position + new Vector3(0, cameraTargetHeight + 5f, cameraDistance);
                if (started && Altitude < 500f) desired += Random.insideUnitSphere * 0.14f;
                chaseCamera.transform.position = Vector3.Lerp(chaseCamera.transform.position, desired, Time.deltaTime * 3f);
                chaseCamera.transform.LookAt(transform.position + Vector3.up * cameraTargetHeight);
                chaseCamera.farClipPlane = 200000f;
            }
            if (telemetryText != null)
            {
                string mode = orbitalSpeedReached ? "ORBITAL TEZLIKKA YETDI" : inSpace ? "OCHIQ KOSMOS" : secondStage ? "IKKINCHI BOSQICH" : "BIRINCHI BOSQICH";
                float fuelPercent = 100f * (stageOneRemaining + stageTwoRemaining) / (stageOneFuel + stageTwoFuel);
                telemetryText.text = "Kosmodrom: Start maydonchasi №1 | " + mode +
                    "\nBalandlik (km): " + (Altitude / 1000f).ToString("N2") +
                    "\nTezlik (km/s): " + (body.velocity.magnitude / 1000f).ToString("N2") +
                    "\nYoqilg‘i quyish: " + fuelPercent.ToString("N1") + "%";
            }
            if (engineSmoke != null && inSpace && engineSmoke.isPlaying) engineSmoke.Stop();
        }

        void RefreshMass()
        {
            body.mass = stageTwoDryMass + stageTwoRemaining + (secondStage ? 0 : stageOneDryMass + stageOneRemaining);
        }
    }
}
