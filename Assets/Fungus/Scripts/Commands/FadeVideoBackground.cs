using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using System.Collections;
using Fungus;

[CommandInfo("Narrative", "Fade Video Background", "Fades video background in or out with audio")]
public class FadeVideoBackground : Command
{
    public VideoPlayer videoPlayer;
    public RawImage rawImage;
    public bool fadeIn = true;
    public float duration = 1f;

    public override void OnEnter()
    {
        StartCoroutine(Fade());
    }

    IEnumerator Fade()
    {
        if (fadeIn)
        {
            videoPlayer.gameObject.SetActive(true);
            rawImage.gameObject.SetActive(true);

            // set starting state: invisible and silent
            Color c = rawImage.color;
            c.a = 0f;
            rawImage.color = c;
            videoPlayer.SetDirectAudioVolume(0, 0f);

            videoPlayer.waitForFirstFrame = true;
            videoPlayer.Prepare();

            // wait until ready
            while (!videoPlayer.isPrepared)
                yield return null;

            videoPlayer.Play();

            // fade in
            float timer = 0f;
            while (timer < duration)
            {
                timer += Time.deltaTime;
                float t = timer / duration;
                c.a = t;
                rawImage.color = c;
                videoPlayer.SetDirectAudioVolume(0, t);
                yield return null;
            }

            c.a = 1f;
            rawImage.color = c;
            videoPlayer.SetDirectAudioVolume(0, 1f);
        }
        else
        {
            // fade out
            Color c = rawImage.color;
            float startAlpha = c.a;
            float startVolume = videoPlayer.GetDirectAudioVolume(0);
            float timer = 0f;

            while (timer < duration)
            {
                timer += Time.deltaTime;
                float t = 1f - (timer / duration);
                c.a = startAlpha * t;
                rawImage.color = c;
                videoPlayer.SetDirectAudioVolume(0, startVolume * t);
                yield return null;
            }

            videoPlayer.Stop();
            videoPlayer.gameObject.SetActive(false);
            rawImage.gameObject.SetActive(false);
        }

        Continue();
    }
}
