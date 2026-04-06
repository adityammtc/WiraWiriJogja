using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Helper sederhana untuk load scene via LoadingScreenManager.
/// Bisa dipanggil dari Fungus (Call Method / Invoke Event)
/// atau dari Button onClick di Inspector.
///
/// Cara pakai:
/// 1. Taruh script ini di GameObject kosong di setiap scene chapter
/// 2. Isi "Scene To Load" di Inspector (misal: "Chapter 2")
/// 3. Di Fungus flowchart, pakai Call Method → targetkan GameObject ini → pilih LoadNextScene()
/// </summary>
public class SceneLoader : MonoBehaviour
{
    [Header("Scene yang akan di-load")]
    [Tooltip("Nama scene tujuan (harus sudah ada di Build Settings)")]
    public string sceneToLoad = "";

    [Header("Opsi tambahan")]
    [Tooltip("Jika true, kembali ke Main Menu. sceneToLoad diabaikan.")]
    public bool goToMainMenu = false;

    /// <summary>
    /// Load scene yang sudah diset di Inspector, dengan loading screen + fun facts.
    /// Panggil dari Fungus Call Method atau Button onClick.
    /// </summary>
    public void LoadNextScene()
    {
        string targetScene = goToMainMenu ? "MainMenu" : sceneToLoad;

        if (string.IsNullOrEmpty(targetScene))
        {
            Debug.LogWarning("SceneLoader: sceneToLoad belum diisi!");
            return;
        }

        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.LoadScene(targetScene);
        }
        else
        {
            Debug.LogWarning("SceneLoader: LoadingScreenManager tidak ditemukan, fallback ke SceneManager.");
            SceneManager.LoadScene(targetScene);
        }
    }

    /// <summary>
    /// Load scene tertentu (override dari Inspector).
    /// Berguna jika satu scene punya beberapa tujuan.
    /// </summary>
    public void LoadSceneByName(string sceneName)
    {
        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.LoadScene(sceneName);
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
