using UnityEngine;
using Fungus;

/// <summary>
/// Pasang script ini di setiap scene yang punya Fungus Localization.
/// Script ini akan menerapkan bahasa yang dipilih pemain di Settings.
/// </summary>
public class LanguageInitializer : MonoBehaviour
{
    void Start()
    {
        string langCode = SettingsManager.GetCurrentLanguageCode();
        SetLanguage.mostRecentLanguage = langCode;

        var localization = FindObjectOfType<Localization>();
        if (localization != null)
        {
            localization.SetActiveLanguage(langCode, true);
        }
    }
}
