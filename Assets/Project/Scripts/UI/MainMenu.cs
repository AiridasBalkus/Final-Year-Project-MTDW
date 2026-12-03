using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject panel; // the buttons
    public ControlsPanel controlsPanel;
    public Button newGameButton;
    public Button controlsButton;
    public Button quitButton;
    public string firstScene = "Area01";

    void Awake()
    {
        newGameButton.onClick.AddListener(NewGame);
        controlsButton.onClick.AddListener(OpenControls);
        quitButton.onClick.AddListener(AppQuit.Quit);
        controlsPanel.Closed += OnControlsClosed;
        controlsPanel.gameObject.SetActive(false);
    }

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        EventSystem.current.SetSelectedGameObject(newGameButton.gameObject);
        Debug.Log("[Menu] main menu");
    }

    void NewGame()
    {
        Debug.Log("[Menu] new game");
        SceneManager.LoadScene(firstScene);
    }

    void OpenControls()
    {
        panel.SetActive(false);
        controlsPanel.Open();
    }

    void OnControlsClosed()
    {
        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(controlsButton.gameObject);
    }

    void Update()
    {
        if (panel.activeSelf && EventSystem.current.currentSelectedGameObject == null)
            EventSystem.current.SetSelectedGameObject(newGameButton.gameObject);
    }
}
