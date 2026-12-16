using UnityEngine;
 
public class CursorCheck : MonoBehaviour
{
    private static CursorCheck instance;
    private bool? wasFullscreen;  

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateOnStartup()
    {
        if (instance != null) return;
        new GameObject("CursorCheck").AddComponent<CursorCheck>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);  
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        bool fullscreen = Screen.fullScreen;

        if (wasFullscreen == fullscreen) return;
        wasFullscreen = fullscreen;

        Cursor.visible = !fullscreen;
        Cursor.lockState = fullscreen ? CursorLockMode.Locked : CursorLockMode.None;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus) wasFullscreen = null;
    }
}
