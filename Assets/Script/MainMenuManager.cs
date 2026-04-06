using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject mainMenuPanel;
    public GameObject chapterSelectPanel;
    public GameObject settingsPanel;
    public GameObject exitConfirmPanel;

    [Header("Pengaturan Scene")]
    [Tooltip("Nama scene untuk New Game (harus ada di Build Settings)")]
    public string newGameSceneName = "Dialog Scene Test";

    [Tooltip("Nama scene tiap chapter (placeholder: semua ke chapter 1)")]
    public string chapter1SceneName = "Dialog Scene Test";
    public string chapter2SceneName = "Dialog Scene Test";
    public string chapter3SceneName = "Dialog Scene Test";

    void Start()
    {
        // Pastikan hanya panel menu utama yang aktif saat mulai
        mainMenuPanel.SetActive(true);
        chapterSelectPanel.SetActive(false);
        settingsPanel.SetActive(false);
        exitConfirmPanel.SetActive(false);

        // Stop musik dari scene sebelumnya (cari FungusManager yang DontDestroyOnLoad)
        StopAllFungusMusic();

        // Pastikan audio tidak dalam keadaan paused
        AudioListener.pause = false;
    }

    // === TOMBOL MENU UTAMA ===

    public void OnNewGameClicked()
    {
        LoadSceneWithLoading(newGameSceneName);
    }

    public void OnSelectChapterClicked()
    {
        mainMenuPanel.SetActive(false);
        chapterSelectPanel.SetActive(true);
    }

    public void OnSettingsClicked()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void OnExitClicked()
    {
        exitConfirmPanel.SetActive(true);
    }

    // === PANEL SELECT CHAPTER ===

    public void OnChapter1Clicked()
    {
        LoadSceneWithLoading(chapter1SceneName);
    }

    public void OnChapter2Clicked()
    {
        LoadSceneWithLoading(chapter2SceneName);
    }

    public void OnChapter3Clicked()
    {
        LoadSceneWithLoading(chapter3SceneName);
    }

    public void OnChapterBackClicked()
    {
        chapterSelectPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // === PANEL SETTINGS ===

    public void OnSettingsBackClicked()
    {
        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // === PANEL KONFIRMASI KELUAR ===

    public void OnExitConfirmYes()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OnExitConfirmNo()
    {
        exitConfirmPanel.SetActive(false);
    }

    private void LoadSceneWithLoading(string sceneName)
    {
        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.LoadScene(sceneName);
        }
        else
        {
            // Fallback jika LoadingScreenManager belum ada di scene
            SceneManager.LoadScene(sceneName);
        }
    }

    // Cari GameObject FungusManager dan stop semua AudioSource-nya
    private void StopAllFungusMusic()
    {
        GameObject fungusManager = GameObject.Find("FungusManager");
        if (fungusManager != null)
        {
            foreach (var source in fungusManager.GetComponents<AudioSource>())
            {
                source.Stop();
                source.clip = null;
            }
        }
    }
}
