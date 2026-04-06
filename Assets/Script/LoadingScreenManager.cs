using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LoadingScreenManager : MonoBehaviour
{
    public static LoadingScreenManager Instance { get; private set; }

    [Header("UI References")]
    [Tooltip("Canvas utama loading screen (harus punya CanvasGroup)")]
    public CanvasGroup loadingCanvasGroup;

    [Tooltip("Text untuk menampilkan fun fact")]
    public TextMeshProUGUI funFactText;

    [Tooltip("Text kecil 'Tap untuk fun fact berikutnya' (opsional)")]
    public TextMeshProUGUI tapHintText;

    [Tooltip("Loading indicator / spinner (opsional, misal Image atau animasi)")]
    public GameObject loadingIndicator;

    [Header("Fade Settings")]
    [Tooltip("Durasi fade in (detik)")]
    public float fadeInDuration = 0.5f;

    [Tooltip("Durasi fade out (detik)")]
    public float fadeOutDuration = 0.5f;

    [Tooltip("Durasi minimum loading screen tampil (detik) - untuk 'fake loading'")]
    public float minimumLoadingTime = 3f;

    [Header("Fun Fact Settings")]
    [Tooltip("Interval pergantian fun fact otomatis (detik)")]
    public float funFactInterval = 6f;

    [Tooltip("Daftar fun fact yang ditampilkan secara acak")]
    [TextArea(2, 4)]
    public List<string> funFacts = new List<string>()
    {
        "Yogyakarta adalah satu-satunya daerah istimewa di Indonesia yang masih dipimpin oleh Sultan.",
        "Malioboro berasal dari kata 'Marlborough', nama seorang jenderal Inggris.",
        "Candi Prambanan memiliki 240 candi, menjadikannya kompleks candi Hindu terbesar di Indonesia.",
        "Tugu Yogyakarta dibangun pada tahun 1755 oleh Sri Sultan Hamengkubuwono I.",
        "Gudeg adalah makanan khas Yogyakarta yang terbuat dari nangka muda.",
        "Keraton Yogyakarta dibangun pada tahun 1755-1756 oleh Sultan Hamengkubuwono I.",
        "Pantai Parangtritis terkenal dengan legenda Nyi Roro Kidul.",
        "Yogyakarta memiliki lebih dari 50 museum, menjadikannya kota museum di Indonesia.",
        "Batik Yogyakarta memiliki motif khas yang berbeda dengan batik dari daerah lain.",
        "Jalan Malioboro panjangnya sekitar 1 km dari Tugu hingga perempatan Kantor Pos.",
    };

    // State
    private int currentFactIndex = -1;
    private List<int> shuffledIndices = new List<int>();
    private int shufflePosition = 0;
    private Coroutine autoSwitchCoroutine;
    private bool isLoading = false;

    void Awake()
    {
        // Singleton pattern with DontDestroyOnLoad
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Mulai dalam keadaan tersembunyi
        if (loadingCanvasGroup != null)
        {
            loadingCanvasGroup.alpha = 0f;
            loadingCanvasGroup.gameObject.SetActive(false);
            loadingCanvasGroup.interactable = false;
            loadingCanvasGroup.blocksRaycasts = false;
        }
    }

    /// <summary>
    /// Panggil ini untuk load scene dengan loading screen + fun facts.
    /// </summary>
    public void LoadScene(string sceneName)
    {
        if (isLoading) return;
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        isLoading = true;

        // Aktifkan loading screen
        loadingCanvasGroup.gameObject.SetActive(true);

        // Reset fun fact
        ShuffleIndices();
        ShowNextFunFact();

        // Mulai auto-switch fun facts
        autoSwitchCoroutine = StartCoroutine(AutoSwitchFunFacts());

        // === FADE IN ===
        yield return StartCoroutine(Fade(0f, 1f, fadeInDuration));
        loadingCanvasGroup.interactable = true;
        loadingCanvasGroup.blocksRaycasts = true;

        // === LOAD SCENE ASYNC ===
        float loadStartTime = Time.unscaledTime;
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        // Tunggu sampai scene hampir selesai load (progress 0.9 = done, menunggu activation)
        while (asyncLoad.progress < 0.9f)
        {
            yield return null;
        }

        // Tunggu minimum loading time (fake loading untuk baca fun facts)
        float elapsed = Time.unscaledTime - loadStartTime;
        if (elapsed < minimumLoadingTime)
        {
            yield return new WaitForSecondsRealtime(minimumLoadingTime - elapsed);
        }

        // Aktifkan scene
        asyncLoad.allowSceneActivation = true;

        // Tunggu scene benar-benar aktif
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Stop auto-switch
        if (autoSwitchCoroutine != null)
        {
            StopCoroutine(autoSwitchCoroutine);
            autoSwitchCoroutine = null;
        }

        // === FADE OUT ===
        loadingCanvasGroup.interactable = false;
        loadingCanvasGroup.blocksRaycasts = false;
        yield return StartCoroutine(Fade(1f, 0f, fadeOutDuration));

        // Sembunyikan loading screen
        loadingCanvasGroup.gameObject.SetActive(false);
        isLoading = false;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float elapsed = 0f;
        loadingCanvasGroup.alpha = from;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            loadingCanvasGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        loadingCanvasGroup.alpha = to;
    }

    private IEnumerator AutoSwitchFunFacts()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(funFactInterval);
            ShowNextFunFact();
        }
    }

    /// <summary>
    /// Dipanggil dari Button onClick atau dari klik area loading screen.
    /// Ganti fun fact secara manual.
    /// </summary>
    public void OnLoadingScreenClicked()
    {
        if (!isLoading) return;

        ShowNextFunFact();

        // Reset timer auto-switch
        if (autoSwitchCoroutine != null)
        {
            StopCoroutine(autoSwitchCoroutine);
        }
        autoSwitchCoroutine = StartCoroutine(AutoSwitchFunFacts());
    }

    private void ShowNextFunFact()
    {
        if (funFacts.Count == 0) return;

        if (shufflePosition >= shuffledIndices.Count)
        {
            ShuffleIndices();
        }

        // Pastikan tidak menampilkan fact yang sama berturut-turut
        int nextIndex = shuffledIndices[shufflePosition];
        if (nextIndex == currentFactIndex && funFacts.Count > 1)
        {
            shufflePosition++;
            if (shufflePosition >= shuffledIndices.Count)
            {
                ShuffleIndices();
            }
            nextIndex = shuffledIndices[shufflePosition];
        }

        currentFactIndex = nextIndex;
        shufflePosition++;

        if (funFactText != null)
        {
            funFactText.text = funFacts[currentFactIndex];
        }
    }

    private void ShuffleIndices()
    {
        shuffledIndices.Clear();
        for (int i = 0; i < funFacts.Count; i++)
        {
            shuffledIndices.Add(i);
        }

        // Fisher-Yates shuffle
        for (int i = shuffledIndices.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = shuffledIndices[i];
            shuffledIndices[i] = shuffledIndices[j];
            shuffledIndices[j] = temp;
        }

        shufflePosition = 0;
    }
}
