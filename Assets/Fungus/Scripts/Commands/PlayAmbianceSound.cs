using UnityEngine;
using System.Collections;

namespace Fungus
{
    [CommandInfo("Audio",
                 "Play Ambiance Sound",
                 "Plays a background sound to be overlayed on top of the music. Only one Ambiance can be played at a time.")]
    [AddComponentMenu("")]
    public class PlayAmbianceSound : Command
    {
        [Tooltip("Sound effect clip to play")]
        [SerializeField]
        protected AudioClip soundClip;

        [Range(0, 1)]
        [Tooltip("Volume level of the sound effect")]
        [SerializeField]
        protected float volume = 1;

        [Tooltip("Loop the ambiance sound")]
        [SerializeField]
        protected bool loop;

        [Tooltip("Fade in duration in seconds. Set to 0 for instant play.")]
        [SerializeField]
        protected float fadeDuration = 0f;

        #region Public members

        public override void OnEnter()
        {
            if (soundClip == null)
            {
                Continue();
                return;
            }

            var musicManager = FungusManager.Instance.MusicManager;

            if (fadeDuration > 0f)
            {
                // Play at 0 volume first, then fade in
                musicManager.PlayAmbianceSound(soundClip, loop, 0f);
                StartCoroutine(FadeIn(musicManager));
            }
            else
            {
                musicManager.PlayAmbianceSound(soundClip, loop, volume);
            }

            Continue();
        }

        private IEnumerator FadeIn(MusicManager musicManager)
        {
            // Get the ambiance AudioSource from MusicManager
            // We need to access it to lerp the volume
            var audioSource = musicManager.GetComponent<AudioSource>();

            // Find the correct AudioSource (ambiance is usually the second one)
            var sources = musicManager.GetComponents<AudioSource>();
            if (sources.Length > 1)
            {
                audioSource = sources[1]; // ambiance source
            }

            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                audioSource.volume = Mathf.Lerp(0f, volume, elapsed / fadeDuration);
                yield return null;
            }
            audioSource.volume = volume;
        }

        public override string GetSummary()
        {
            if (soundClip == null)
            {
                return "Error: No sound clip selected";
            }
            return soundClip.name;
        }

        public override Color GetButtonColor()
        {
            return new Color32(242, 209, 176, 255);
        }

        #endregion
    }
}