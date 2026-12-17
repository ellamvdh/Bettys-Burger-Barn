using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class PauseMenuController : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject settingsPanel;

    [Header("Default Select")]
    [SerializeField] private GameObject firstSettingsElement;

    [Header("Input ()")]
    [SerializeField] private InputActionReference[] pauseActions;   
    [SerializeField] private InputActionReference[] cancelActions; 

    [Header("Scenes")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    public static bool IsPaused { get; private set; }

    private void OnEnable()
    {
        EnableAll(pauseActions);
        EnableAll(cancelActions);
    }

    private void Start()
    {
        settingsPanel.SetActive(false);
        IsPaused = false;
    }

    private void Update()
    {
        if (General_Game_Manager.Instance != null && General_Game_Manager.Instance.IsGameOver) return;

        if (!IsPaused)
        {
            if (AnyPressed(pauseActions)) Pause();
        }
        else if (AnyPressed(cancelActions)) 
        {
            Resume();
        }
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        //AudioListener.pause = true;
        settingsPanel.SetActive(true);
        Select(firstSettingsElement);
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        //AudioListener.pause = false;
        settingsPanel.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        IsPaused = false;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void EnableAll(InputActionReference[] refs)
    {
        if (refs == null) return;
        foreach (var r in refs)
        {
            if (r == null) Debug.LogWarning($"{name}: an empty slot in the input action list.", this);
            else r.action.Enable();
        }
    }

    private static bool AnyPressed(InputActionReference[] refs)
    {
        if (refs == null) return false;
        foreach (var r in refs)
            if (r != null && r.action.WasPressedThisFrame()) return true;
        return false;
    }

    private void Select(GameObject target)
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(target);
    }
}
