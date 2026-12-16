using UnityEngine;
using UnityEngine.UI;

public class FullscreenToggle : MonoBehaviour
{
    [SerializeField] Toggle toggle;
    [SerializeField] int defaultWindowedWidth = 1280;
    [SerializeField] int defaultWindowedHeight = 720;

    const string WidthKey = "WindowedWidth";
    const string HeightKey = "WindowedHeight";

    void Start()
    {
        if (toggle == null)
        {
            return;
        }
        toggle.SetIsOnWithoutNotify(Screen.fullScreen);
        toggle.onValueChanged.AddListener(SetFullscreen);
    }

    public void SetFullscreen(bool isOn)
    {
        if (isOn)
        {
            if (!Screen.fullScreen)
            {
                PlayerPrefs.SetInt(WidthKey, Screen.width);
                PlayerPrefs.SetInt(HeightKey, Screen.height);
                PlayerPrefs.Save();
            }
            var res = Screen.currentResolution;
            Screen.SetResolution(res.width, res.height, FullScreenMode.FullScreenWindow);
        }
        else
        {
            int w = PlayerPrefs.GetInt(WidthKey, defaultWindowedWidth);
            int h = PlayerPrefs.GetInt(HeightKey, defaultWindowedHeight);
            var res = Screen.currentResolution;
            Screen.SetResolution(Mathf.Min(w, res.width), Mathf.Min(h, res.height), FullScreenMode.Windowed);
        }
    }
}