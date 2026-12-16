using UnityEngine;
using UnityEngine.UI;

public class VolumeSettingsUI : MonoBehaviour
{
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;

    [Tooltip("Preview soundEffect while sliding")]
    [SerializeField] SoundEffect sfxPreview;

    float lastPreviewTime;

    void Start()
    {
        AudioManager audio = AudioManager.Instance;
        if (audio == null)
        {
            Debug.LogWarning("VolumeSettingsUI: no AudioManager in the scene.");
            return;
        }

        SetupSlider(musicSlider, audio.MusicVolume);
        SetupSlider(sfxSlider, audio.SfxVolume);

        musicSlider.onValueChanged.AddListener(OnMusicChanged);
        sfxSlider.onValueChanged.AddListener(OnSfxChanged);
    }

    void OnDestroy()
    {
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(OnMusicChanged);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(OnSfxChanged);
    }

    static void SetupSlider(Slider slider, float value)
    {
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.SetValueWithoutNotify(value);
    }

    void OnMusicChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(value);
    }

    void OnSfxChanged(float value)
    {
        if (AudioManager.Instance == null) return;
        AudioManager.Instance.SetSfxVolume(value);

        // Prevents SFX spam while changing volume
        if (sfxPreview != null && Time.unscaledTime - lastPreviewTime > 0.1f)
        {
            lastPreviewTime = Time.unscaledTime;
            AudioManager.Instance.PlaySfx(sfxPreview);
        }
    }
}
