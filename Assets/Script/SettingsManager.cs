using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Fungus;

public class SettingsManager : MonoBehaviour
{
    [Header("Volume BGM")]
    [Tooltip("Slider untuk mengatur volume BGM (0.0 - 1.0)")]
    public Slider bgmSlider;

    [Header("Bahasa Subtitle")]
    [Tooltip("Dropdown untuk memilih bahasa subtitle")]
    public TMP_Dropdown languageDropdown;

    // Key untuk PlayerPrefs
    private const string VOLUME_KEY = "bgm_volume";
    private const string LANGUAGE_KEY = "subtitle_language";

    // Index 0 = "id" (Indonesia), Index 1 = "en" (English)
    private static readonly string[] languageCodes = { "id", "en" };

    void Start()
    {
        // --- Inisialisasi Volume ---
        float savedVolume = PlayerPrefs.GetFloat(VOLUME_KEY, 1f);
        bgmSlider.value = savedVolume;
        AudioListener.volume = savedVolume;
        bgmSlider.onValueChanged.AddListener(OnVolumeChanged);

        // --- Inisialisasi Bahasa ---
        int savedLangIndex = PlayerPrefs.GetInt(LANGUAGE_KEY, 0);
        if (languageDropdown != null)
        {
            languageDropdown.value = savedLangIndex;
            languageDropdown.onValueChanged.AddListener(OnLanguageChanged);
        }
        ApplyLanguage(savedLangIndex);
    }

    public void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VOLUME_KEY, value);
        PlayerPrefs.Save();
    }

    public void OnLanguageChanged(int index)
    {
        ApplyLanguage(index);
        PlayerPrefs.SetInt(LANGUAGE_KEY, index);
        PlayerPrefs.Save();
    }

    private void ApplyLanguage(int index)
    {
        if (index < 0 || index >= languageCodes.Length) return;

        string langCode = languageCodes[index];
        SetLanguage.mostRecentLanguage = langCode;

        var localization = FindObjectOfType<Localization>();
        if (localization != null)
        {
            localization.SetActiveLanguage(langCode, true);
        }
    }

    // Fungsi statis agar script lain bisa cek bahasa aktif
    public static string GetCurrentLanguageCode()
    {
        int index = PlayerPrefs.GetInt(LANGUAGE_KEY, 0);
        if (index >= 0 && index < languageCodes.Length)
            return languageCodes[index];
        return "id";
    }
}
