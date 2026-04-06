using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Manages the level map UI panel with slide animation and level lock/unlock.
///
/// Setup:
/// 1. Buat Canvas → Panel (ini mapPanel). Posisi awal di bawah layar.
/// 2. Di dalam Panel, taruh Button untuk setiap level.
/// 3. Drag button-button itu ke array "levelButtons" di Inspector.
/// 4. Drag icon sprites ke lockedIcon/unlockedIcon/completedIcon.
/// 5. Panggil ShowMap() dan HideMap() dari Fungus atau script lain.
/// </summary>
public class LevelMapManager : MonoBehaviour
{
    public static LevelMapManager Instance { get; private set; }

    [Header("Map Panel")]
    [Tooltip("Panel utama yang berisi map dan tombol-tombol level")]
    public RectTransform mapPanel;

    [Tooltip("Durasi animasi slide (detik)")]
    public float slideDuration = 0.5f;

    [Header("Level Buttons")]
    [Tooltip("Drag semua button level ke sini, urut dari level 1")]
    public Button[] levelButtons;

    [Header("Level State Icons (Optional)")]
    [Tooltip("Icon untuk level yang terkunci")]
    public Sprite lockedIcon;
    [Tooltip("Icon untuk level yang bisa dimainkan (unlocked)")]
    public Sprite unlockedIcon;
    [Tooltip("Icon untuk level yang sudah selesai")]
    public Sprite completedIcon;

    [Header("Level State Colors")]
    public Color lockedColor = new Color(0.3f, 0.3f, 0.3f, 1f);
    public Color unlockedColor = Color.white;
    public Color completedColor = new Color(0.5f, 0.5f, 0.5f, 1f);

    // State per level: 0=locked, 1=unlocked/playable, 2=completed
    private int[] levelStates;
    private Vector2 hiddenPosition;
    private Vector2 shownPosition;
    private bool isVisible = false;
    private Coroutine slideCoroutine;

    // Callback saat level dipilih
    public System.Action<int> onLevelSelected;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Hitung posisi hidden (di bawah layar) dan shown (tengah)
        if (mapPanel != null)
        {
            shownPosition = Vector2.zero;
            // Geser ke bawah sejauh tinggi layar + panel
            hiddenPosition = new Vector2(0, -Screen.height - mapPanel.rect.height);
            mapPanel.anchoredPosition = hiddenPosition;
            mapPanel.gameObject.SetActive(false);
        }

        // Init level states (semua locked by default)
        levelStates = new int[levelButtons.Length];

        // Setup button click listeners
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelIndex = i; // capture for lambda
            levelButtons[i].onClick.AddListener(() => OnLevelClicked(levelIndex));
        }
    }

    /// <summary>
    /// Set state untuk satu level.
    /// state: 0=locked, 1=unlocked (bisa diklik), 2=completed (sudah selesai)
    /// </summary>
    public void SetLevelState(int levelIndex, int state)
    {
        if (levelIndex < 0 || levelIndex >= levelStates.Length) return;
        levelStates[levelIndex] = state;
        UpdateButtonVisual(levelIndex);
    }

    /// <summary>
    /// Set state untuk semua level sekaligus.
    /// Contoh: SetAllLevelStates(2, 2, 1, 0) = level 1 completed, level 2 completed, level 3 unlocked, level 4 locked
    /// </summary>
    public void SetAllLevelStates(params int[] states)
    {
        for (int i = 0; i < states.Length && i < levelStates.Length; i++)
        {
            levelStates[i] = states[i];
        }
        UpdateAllButtonVisuals();
    }

    /// <summary>
    /// Shortcut: Unlock sampai level tertentu (level sebelumnya jadi completed).
    /// Contoh: UnlockUpToLevel(2) → level 1=completed, level 2=unlocked, level 3+=locked
    /// </summary>
    public void UnlockUpToLevel(int levelNumber)
    {
        for (int i = 0; i < levelStates.Length; i++)
        {
            if (i < levelNumber - 1)
                levelStates[i] = 2; // completed
            else if (i == levelNumber - 1)
                levelStates[i] = 1; // unlocked
            else
                levelStates[i] = 0; // locked
        }
        UpdateAllButtonVisuals();
    }

    /// <summary>
    /// Tampilkan map dengan animasi slide dari bawah.
    /// </summary>
    public void ShowMap()
    {
        if (isVisible) return;

        UpdateAllButtonVisuals();
        mapPanel.gameObject.SetActive(true);

        if (slideCoroutine != null) StopCoroutine(slideCoroutine);
        slideCoroutine = StartCoroutine(SlidePanel(hiddenPosition, shownPosition, true));
    }

    /// <summary>
    /// Sembunyikan map dengan animasi slide ke bawah.
    /// </summary>
    public void HideMap()
    {
        if (!isVisible) return;

        if (slideCoroutine != null) StopCoroutine(slideCoroutine);
        slideCoroutine = StartCoroutine(SlidePanel(shownPosition, hiddenPosition, false));
    }

    private IEnumerator SlidePanel(Vector2 from, Vector2 to, bool showing)
    {
        float elapsed = 0f;
        mapPanel.anchoredPosition = from;

        while (elapsed < slideDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / slideDuration;
            // EaseOutBack for showing, EaseInBack for hiding
            float eased = showing ? EaseOutBack(t) : EaseInBack(t);
            mapPanel.anchoredPosition = Vector2.LerpUnclamped(from, to, eased);
            yield return null;
        }

        mapPanel.anchoredPosition = to;
        isVisible = showing;

        if (!showing)
        {
            mapPanel.gameObject.SetActive(false);
        }
    }

    private void OnLevelClicked(int levelIndex)
    {
        // Hanya bisa diklik kalau unlocked (state 1)
        if (levelStates[levelIndex] != 1) return;

        onLevelSelected?.Invoke(levelIndex);
        HideMap();
    }

    private void UpdateAllButtonVisuals()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            UpdateButtonVisual(i);
        }
    }

    private void UpdateButtonVisual(int index)
    {
        if (index < 0 || index >= levelButtons.Length) return;

        Button btn = levelButtons[index];
        int state = levelStates[index];
        Image img = btn.GetComponent<Image>();

        switch (state)
        {
            case 0: // Locked
                btn.interactable = false;
                if (img != null) img.color = lockedColor;
                SetButtonIcon(btn, lockedIcon);
                break;

            case 1: // Unlocked / playable
                btn.interactable = true;
                if (img != null) img.color = unlockedColor;
                SetButtonIcon(btn, unlockedIcon);
                break;

            case 2: // Completed
                btn.interactable = false;
                if (img != null) img.color = completedColor;
                SetButtonIcon(btn, completedIcon);
                break;
        }
    }

    private void SetButtonIcon(Button btn, Sprite icon)
    {
        if (icon == null) return;
        // Cari child Image untuk icon (bukan Image button itu sendiri)
        Image[] images = btn.GetComponentsInChildren<Image>();
        if (images.Length > 1)
        {
            images[1].sprite = icon; // images[0] = button bg, images[1] = icon child
        }
    }

    // Easing functions
    private float EaseOutBack(float t)
    {
        float c1 = 1.70158f;
        float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }

    private float EaseInBack(float t)
    {
        float c1 = 1.70158f;
        float c3 = c1 + 1f;
        return c3 * t * t * t - c1 * t * t;
    }
}
