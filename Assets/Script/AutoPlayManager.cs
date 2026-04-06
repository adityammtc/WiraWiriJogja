using UnityEngine;
using UnityEngine.UI;
using Fungus;
using System.Collections; // Perlu ini untuk IEnumerator (Animasi)

public class AutoPlayManager : MonoBehaviour
{
    [Header("Fungus References")]
    public SayDialog sayDialog;

    [Header("UI References")]
    [Tooltip("Drag Button Auto Play ke sini")]
    public Button autoButton;

    [Header("Settings")]
    public float delayBetweenLines = 1.5f;

    [Header("Visual Effects")]
    public Color activeColor = new Color(0.6f, 0.6f, 0.6f, 1f); // Warna saat aktif
    public float shrinkScale = 0.9f; // Ukuran akhir saat aktif (90%)
    
    [Header("Animation Settings")]
    public float animationDuration = 0.2f; // Seberapa cepat animasinya

    // Internal Variables
    private bool isAutoActive = false;
    private float timer = 0f;
    private Writer writer;
    private DialogInput dialogInput;
    
    private Image buttonImage; 
    private Vector3 originalScale;
    private Coroutine currentAnimation; // Untuk menyimpan proses animasi yang sedang jalan

    void Start()
    {
        // 1. Setup Fungus
        if (sayDialog != null)
        {
            writer = sayDialog.GetComponent<Writer>();
            dialogInput = sayDialog.GetComponent<DialogInput>();
        }

        // 2. Setup Button
        if (autoButton != null)
        {
            autoButton.onClick.AddListener(ToggleAuto);
            buttonImage = autoButton.GetComponent<Image>();
            originalScale = autoButton.transform.localScale;

            if (buttonImage == null)
                Debug.LogWarning("AutoPlayManager: Tombol tidak memiliki komponen Image!");
        }
        else
        {
            Debug.LogError("AutoPlayManager: Auto Button belum di-assign!");
        }
    }

    void Update()
    {
        // Logika Auto Play Fungus
        if (!isAutoActive || writer == null || dialogInput == null) return;

        if (writer.IsWaitingForInput)
        {
            timer += Time.deltaTime;
            if (timer >= delayBetweenLines)
            {
                dialogInput.SetNextLineFlag();
                timer = 0f;
            }
        }
        else
        {
            timer = 0f;
        }
    }

    public void ToggleAuto()
    {
        isAutoActive = !isAutoActive;
        UpdateVisualsWithBoing();
    }

    public void StopAuto()
    {
        if (isAutoActive)
        {
            isAutoActive = false;
            UpdateVisualsWithBoing();
        }
    }

    void UpdateVisualsWithBoing()
    {
        if (autoButton == null) return;

        // 1. Ganti Warna (Langsung berubah, tidak perlu animasi)
        if (buttonImage != null)
        {
            buttonImage.color = isAutoActive ? activeColor : Color.white;
        }

        // 2. Tentukan ukuran target akhir
        // Jika aktif: ukuran asli * shrinkScale (misal 0.9)
        // Jika mati: ukuran asli (1.0)
        Vector3 targetScale = isAutoActive ? originalScale * shrinkScale : originalScale;

        // 3. Jalankan Animasi Boing
        if (currentAnimation != null) StopCoroutine(currentAnimation); // Hentikan animasi sebelumnya jika ada
        currentAnimation = StartCoroutine(AnimateBoing(targetScale));
    }

    // Coroutine untuk membuat efek membal (Boing)
    IEnumerator AnimateBoing(Vector3 targetEndScale)
    {
        float timeElapsed = 0f;
        
        // Fase 1: Squash (Mengecil drastis sebentar - efek ditekan)
        Vector3 squashScale = originalScale * 0.7f; // Mengecil jadi 70% sebentar
        Vector3 startScale = autoButton.transform.localScale;

        // Gerak cepat ke ukuran squash (0.05 detik)
        while (timeElapsed < 0.05f)
        {
            autoButton.transform.localScale = Vector3.Lerp(startScale, squashScale, timeElapsed / 0.05f);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        // Fase 2: Overshoot (Membesar sedikit melebihi target - efek membal)
        timeElapsed = 0f;
        Vector3 overshootScale = targetEndScale * 1.1f; // Lebih besar 10% dari target akhir
        
        // Gerak ke overshoot (setengah durasi sisa)
        float durationPart2 = animationDuration * 0.5f;
        while (timeElapsed < durationPart2)
        {
            autoButton.transform.localScale = Vector3.Lerp(squashScale, overshootScale, timeElapsed / durationPart2);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        // Fase 3: Settle (Kembali ke ukuran target akhir)
        timeElapsed = 0f;
        float durationPart3 = animationDuration * 0.5f;
        while (timeElapsed < durationPart3)
        {
            autoButton.transform.localScale = Vector3.Lerp(overshootScale, targetEndScale, timeElapsed / durationPart3);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        // Pastikan ukuran pas di akhir
        autoButton.transform.localScale = targetEndScale;
    }
}