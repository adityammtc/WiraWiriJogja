using UnityEngine;
using UnityEngine.UI;

public class AudioMuter : MonoBehaviour
{
    [Header("Button Visuals (Optional)")]
    [Tooltip("Image icon saat audio ON")]
    public Sprite soundOnIcon;
    [Tooltip("Image icon saat audio OFF/Muted")]
    public Sprite soundOffIcon;
    [Tooltip("Image component dari button (untuk ganti icon)")]
    public Image buttonImage;

    private bool isMuted = false;

    void Start()
    {
        // Restore mute state dari PlayerPrefs
        isMuted = PlayerPrefs.GetInt("IsMuted", 0) == 1;
        ApplyMute();
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        ApplyMute();

        // Simpan state supaya persist antar scene
        PlayerPrefs.SetInt("IsMuted", isMuted ? 1 : 0);
    }

    private void ApplyMute()
    {
        // Volume 0 = mute semua suara, 1 = normal
        AudioListener.volume = isMuted ? 0f : 1f;

        // Update icon jika ada
        if (buttonImage != null)
        {
            if (isMuted && soundOffIcon != null)
                buttonImage.sprite = soundOffIcon;
            else if (!isMuted && soundOnIcon != null)
                buttonImage.sprite = soundOnIcon;
        }
    }
}
