using UnityEngine;

namespace Impounded
{
    /// <summary>
    /// Animal Crossing style voice blips. The blip sample itself is synthesized
    /// at startup (a short decaying sine chirp), so no audio asset is needed.
    /// One blip, re-pitched per speaker:
    ///   - basePitch: low for the dog, high for the cat
    ///   - per-letter random jitter
    ///   - vowels nudged to a different pitch than consonants
    ///   - spaces/punctuation are silent
    ///   - throttled so fast text doesn't machine-gun
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AnimaleseVoice : MonoBehaviour
    {
        [Tooltip("Frequency of the raw blip sample before per-speaker pitching.")]
        [SerializeField] private float baseFrequency = 520f;
        [SerializeField] private float blipDuration = 0.075f;
        [Tooltip("Minimum time between blips, so fast text doesn't machine-gun.")]
        [SerializeField] private float minBlipInterval = 0.045f;
        [Range(0f, 1f)]
        [SerializeField] private float volume = 0.7f;

        private const string Vowels = "aeiouyAEIOUYåäöÅÄÖ";

        private AudioSource source;
        private AudioClip blip;
        private float lastBlipTime = float.NegativeInfinity;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            blip = GenerateBlip();
        }

        public void PlayBlip(char letter, float basePitch, float pitchJitter, float vowelPitchScale)
        {
            if (!char.IsLetterOrDigit(letter))
                return;
            if (Time.unscaledTime - lastBlipTime < minBlipInterval)
                return;

            bool isVowel = Vowels.IndexOf(letter) >= 0;
            float pitch = basePitch * (isVowel ? vowelPitchScale : 1f);
            pitch *= Random.Range(1f - pitchJitter, 1f + pitchJitter);

            source.pitch = pitch;
            source.PlayOneShot(blip, volume);
            lastBlipTime = Time.unscaledTime;
        }

        private AudioClip GenerateBlip()
        {
            int sampleRate = AudioSettings.outputSampleRate;
            if (sampleRate <= 0)
                sampleRate = 44100;

            int sampleCount = Mathf.Max(1, Mathf.RoundToInt(blipDuration * sampleRate));
            var samples = new float[sampleCount];
            float attackSeconds = 0.005f;

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float progress = (float)i / sampleCount;

                // fundamental plus a quiet octave for a chirpier, "talkier" tone
                float wave = Mathf.Sin(2f * Mathf.PI * baseFrequency * t) * 0.8f
                           + Mathf.Sin(4f * Mathf.PI * baseFrequency * t) * 0.2f;

                float attack = Mathf.Clamp01(t / attackSeconds);
                float decay = Mathf.Exp(-5f * progress);
                samples[i] = wave * attack * decay;
            }

            var clip = AudioClip.Create("AnimaleseBlip", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
