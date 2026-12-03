using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// "END OF DEMO", shown by ArenaEntry until the boss exists. Gameplay stays paused while it's up.
public class EndOfDemoScreen : MonoBehaviour
{
    public GamePause gamePause;
    public GameObject panel;
    public Button mainMenuButton;
    public Button quitButton;
    public string mainMenuScene = "MainMenu";

    public bool Visible { get; private set; }

    void Awake()
    {
        mainMenuButton.onClick.AddListener(() => SceneManager.LoadScene(mainMenuScene));
        quitButton.onClick.AddListener(AppQuit.Quit);
        panel.SetActive(false);
    }

    public void Show()
    {
        if (Visible) return;
        Visible = true;
        gamePause.SetPaused(true);
        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(mainMenuButton.gameObject);
        Debug.Log("[Menu] end of demo");
    }

    void Update()
    {
        if (Visible && EventSystem.current.currentSelectedGameObject == null)
            EventSystem.current.SetSelectedGameObject(mainMenuButton.gameObject);
    }
}
