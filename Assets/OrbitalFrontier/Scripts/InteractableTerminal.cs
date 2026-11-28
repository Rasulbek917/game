using UnityEngine;

namespace OrbitalFrontier
{
    public sealed class InteractableTerminal : MonoBehaviour
    {
        [Range(0, 2)] public int missionIndex;
        public bool launchControl;
        public Renderer indicator;
        public AudioSource activationSound;
        public TerminalTone terminalTone;
        public MissionManager missionManager;
        public Color pendingColor = new Color(1f, 0.36f, 0.08f);
        public Color completeColor = new Color(0.1f, 0.9f, 0.25f);

        public string Prompt => launchControl ? "[F] Raketani uchirish" :
            missionManager != null && missionManager.IsComplete(missionIndex) ? "Vazifa bajarilgan" : "[E] Terminalni ishga tushirish";

        void Start() { RefreshIndicator(); }

        public void Activate()
        {
            if (missionManager == null) { Debug.LogError("Terminalda MissionManager yo‘q", this); return; }
            if (launchControl) missionManager.TryLaunch();
            else
            {
                if (!missionManager.IsComplete(missionIndex))
                {
                    if (activationSound != null && activationSound.clip != null) activationSound.Play();
                    else if (terminalTone != null) terminalTone.Play();
                }
                missionManager.Complete(missionIndex);
                RefreshIndicator();
            }
        }

        void RefreshIndicator()
        {
            if (indicator == null || missionManager == null) return;
            Color color = !launchControl && missionManager.IsComplete(missionIndex) ? completeColor : pendingColor;
            Material material = indicator.material;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            else material.color = color;
            if (material.HasProperty("_EmissiveColor")) material.SetColor("_EmissiveColor", color * 1.5f);
        }
    }
}
