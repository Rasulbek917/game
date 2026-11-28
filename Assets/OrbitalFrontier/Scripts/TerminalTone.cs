using UnityEngine;

namespace OrbitalFrontier
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class TerminalTone : MonoBehaviour
    {
        AudioSource source;
        AudioClip tone;

        void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            const int sampleRate = 22050;
            float[] samples = new float[sampleRate / 5];
            for (int i = 0; i < samples.Length; i++)
            {
                float fade = Mathf.Min(1f, i / 500f) * Mathf.Min(1f, (samples.Length - i) / 500f);
                samples[i] = Mathf.Sin(2f * Mathf.PI * 660f * i / sampleRate) * 0.2f * fade;
            }
            tone = AudioClip.Create("Terminal tasdiq ovozi", samples.Length, 1, sampleRate, false);
            tone.SetData(samples, 0);
        }

        public void Play() { if (source != null && tone != null) source.PlayOneShot(tone); }
    }
}
