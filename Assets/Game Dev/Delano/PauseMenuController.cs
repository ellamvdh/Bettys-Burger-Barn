using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Default Select")]
    [SerializeField] private GameObject firstPauseButton;
    [SerializeField] private GameObject firstSettingsElement;

    [Header("Input (Controls_Chef)")]
    [SerializeField] private InputActionReference pauseAction;   
    [SerializeField] private InputActionReference cancelAction;

    [Header("Scenes")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    public static bool IsPaused { get; private set; }

    private void OnEnable()
    {
        pauseAction.action.Enable();
        cancelAction.action.Enable();
    }

    private void Start()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        IsPaused = false;
    }

    private void Update()
    {
        if (!IsPaused)
        {
            if (pauseAction.action.WasPressedThisFrame()) Pause();
            return;
        }

        if (cancelAction.action.WasPressedThisFrame())
        {
            if (settingsPanel.activeSelf) ShowPausePanel(); 
            else Resume();                                  
        }
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        ShowPausePanel();
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
        Select(firstSettingsElement);
    }

    public void ShowPausePanel()
    {
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
        Select(firstPauseButton);
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        IsPaused = false;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void Select(GameObject target)
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(target);
    }
}
