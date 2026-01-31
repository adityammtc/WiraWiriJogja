using UnityEngine;
using UnityEngine.UI;
using Fungus;

public class AutoPlayManager : MonoBehaviour
{
    [Header("References")]
    public SayDialog sayDialog;
    public Button autoButton;
    
    [Header("Settings")]
    public float delayBetweenLines = 1.5f;

    [Header("Visuals (Optional)")]
    public Image targetIconImage; // Drag Image/Icon di dalam tombol Auto ke sini
    public Sprite iconAutoOff;    // Gambar saat Auto mati (misal: tulisan "AUTO")
    public Sprite iconAutoOn;     // Gambar saat Auto nyala (misal: tulisan "STOP" atau Icon Pause)
    public GameObject animationObject; // Object animasi yang mau muncul pas Auto nyala

    private bool isAutoActive = false;
    private float timer = 0f;
    private Writer writer;
    private DialogInput dialogInput;

    void Start()
    {
        if (sayDialog != null)
        {
            writer = sayDialog.GetComponent<Writer>();
            dialogInput = sayDialog.GetComponent<DialogInput>();
        }

        if (autoButton != null)
        {
            autoButton.onClick.AddListener(ToggleAuto);
        }

        // Pastikan visual awal benar (Auto mati)
        UpdateVisuals();
    }

    void Update()
    {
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
        UpdateVisuals();
    }

    public void StopAuto()
    {
        if(isAutoActive)
        {
            isAutoActive = false;
            UpdateVisuals();
        }
    }

    void UpdateVisuals()
    {
        // 1. Ganti Icon (Sprite)
        if (targetIconImage != null)
        {
            // Jika Auto Nyala pake iconAutoOn, kalau mati pake iconAutoOff
            // Kalau iconAutoOn kosong, dia tetep pake iconAutoOff biar ga error
            if (isAutoActive && iconAutoOn != null)
                targetIconImage.sprite = iconAutoOn;
            else if (iconAutoOff != null)
                targetIconImage.sprite = iconAutoOff;
            
            // Set warna putih bersih (biar ga ada tint hijau lagi)
            targetIconImage.color = Color.white; 
        }

        // 2. Nyalakan/Matikan Object Animasi
        if (animationObject != null)
        {
            animationObject.SetActive(isAutoActive);
        }
    }
}