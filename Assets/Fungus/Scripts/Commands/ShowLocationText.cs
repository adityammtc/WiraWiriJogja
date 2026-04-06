using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Fungus;

[CommandInfo("Narrative", "Show Location Text", "Shows location text with fade")]
public class ShowLocationText : Command
{
    public string locationName = "Location";
    public Text locationText;
    public Image background;
    public AudioClip sfx;
    public float fadeInDuration = 0.5f;
    public float displayDuration = 2f;
    public float fadeOutDuration = 0.5f;

    public override void OnEnter()
    {
        StartCoroutine(ShowLocation());
    }

    IEnumerator ShowLocation()
    {
        locationText.text = locationName;
        locationText.gameObject.SetActive(true);
        background.gameObject.SetActive(true);

        if (sfx != null)
            AudioSource.PlayClipAtPoint(sfx, Camera.main.transform.position);

        Color tc = locationText.color;
        Color bc = background.color;
        float timer = 0f;

        // fade in
        while (timer < fadeInDuration)
        {
            timer += Time.deltaTime;
            float t = timer / fadeInDuration;
            tc.a = t;
            bc.a = t;
            locationText.color = tc;
            background.color = bc;
            yield return null;
        }
        tc.a = 1f;
        bc.a = 1f;
        locationText.color = tc;
        background.color = bc;

        yield return new WaitForSeconds(displayDuration);

        // fade out
        timer = 0f;
        while (timer < fadeOutDuration)
        {
            timer += Time.deltaTime;
            float t = 1f - (timer / fadeOutDuration);
            tc.a = t;
            bc.a = t;
            locationText.color = tc;
            background.color = bc;
            yield return null;
        }

        tc.a = 0f;
        bc.a = 0f;
        locationText.color = tc;
        background.color = bc;
        locationText.gameObject.SetActive(false);
        background.gameObject.SetActive(false);

        Continue();
    }
}