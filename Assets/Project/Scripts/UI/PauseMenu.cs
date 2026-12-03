using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Esc / gamepad Start pauses and resumes. Can't open over the death or end-of-demo screen.
public class PauseMenu : MonoBehaviour
{
    public GamePause gamePause;
    public GameLoop gameLoop;
    public DeathScreen deathScreen;
    public EndOfDemoScreen endOfDemo;
    public ControlsPanel controlsPanel;
    public GameObject panel; // the buttons
    public Button resumeButton;
    public Button restartButton;
    public Button controlsButton;
    public Button mainMenuButton;
    public Button quitButton;
    public string mainMenuScene = "MainMenu";

    public bool IsOpen { get; private set; }

    PlayerControls controls;

    void Awake()
    {
        resumeButton.onClick.AddListener(Close);
        restartButton.onClick.AddListener(RestartFromCheckpoint);
        controlsButton.onClick.AddListener(OpenControls);
        mainMenuButton.onClick.AddListener(QuitToMainMenu);
        quitButton.onClick.AddListener(AppQuit.Quit);
        controlsPanel.Closed += OnControlsClosed;
        panel.SetActive(false);
        controlsPanel.gameObject.SetActive(false);
    }

    void OnEnable()
    {
        controls ??= new PlayerControls();
        controls.Menu.Pause.performed += OnPause;
        controls.Menu.Enable();
    }

    void OnDisable()
    {
        controls.Menu.Pause.performed -= OnPause;
        controls.Menu.Disable();
    }

    void OnDestroy()
    {
        controls?.Dispose();
    }

    void OnPause(InputAction.CallbackContext ctx)
    {
        if (controlsPanel.IsOpen) controlsPanel.Close();
        else if (IsOpen) Close();
        else Open();
    }

    public bool CanOpen => !deathScreen.Visible && !endOfDemo.Visible;

    public void Open()
    {
        if (IsOpen || !CanOpen) return;
        IsOpen = true;
        gamePause.SetPaused(true);
        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
        Debug.Log("[Menu] paused");
    }

    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        panel.SetActive(false);
        controlsPanel.gameObject.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
        gamePause.SetPaused(false);
        Debug.Log("[Menu] resumed");
    }

    void RestartFromCheckpoint()
    {
        Close();
        gameLoop.RestartFromCheckpoint();
    }

    void OpenControls()
    {
        panel.SetActive(false);
        controlsPanel.Open();
    }

    void OnControlsClosed()
    {
        if (!IsOpen) return;
        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(controlsButton.gameObject);
    }

    void QuitToMainMenu()
    {
        Debug.Log("[Menu] quit to main menu");
        SceneManager.LoadScene(mainMenuScene);
    }

    void Update()
    {
        if (panel.activeSelf && EventSystem.current.currentSelectedGameObject == null)
            EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
    }
}
