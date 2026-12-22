using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Builds the menu/HUD prefabs and the MainMenu scene; scene references are wired in Area01.
public static class MenuBuilder
{
    const string PrefabFolder = "Assets/Project/Prefabs/UI/";
    const string ControlsPath = PrefabFolder + "ControlsPanel.prefab";
    const string MainMenuScene = "Assets/Scenes/MainMenu.unity";
    const string FontPath = "Assets/Project/Art/Fonts/MedievalSharp/MedievalSharp SDF.asset";

    static readonly Color PanelColor = new Color(0f, 0f, 0f, 0.65f);
    static readonly Color Accent = new Color(0.62f, 0.08f, 0.08f, 1f); // health bar red
    static readonly Color Gold = new Color(0.85f, 0.68f, 0.3f, 1f);
    static TMP_FontAsset font;

    [MenuItem("MTDW/UI/Rebuild Menu Prefabs")]
    public static void BuildPrefabs()
    {
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        BuildControlsPanel();
        BuildPauseMenu();
        BuildVictory();
        BuildBossHealthBar();
        Debug.Log("[Menu] menu prefabs rebuilt");
    }

    [MenuItem("MTDW/UI/Rebuild Main Menu Scene")]
    public static void BuildMainMenu()
    {
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.12f, 0.12f, 0.12f);
        cam.tag = "MainCamera";
        AddEventSystem();

        GameObject canvas = Canvas("MainMenuCanvas", 0);
        Label("Title", canvas.transform, "Mino The Dark Worlds", 96, Color.white, new Vector2(0.5f, 0.72f), new Vector2(1600f, 140f));

        GameObject panel = ButtonColumn("Buttons", canvas.transform, new Vector2(0.5f, 0.38f));
        Button newGame = MakeButton(panel.transform, "New Game");
        Button controls = MakeButton(panel.transform, "Controls");
        Button quit = MakeButton(panel.transform, "Quit");

        ControlsPanel controlsPanel = InstantiateControls(canvas.transform);

        MainMenu menu = canvas.AddComponent<MainMenu>();
        menu.panel = panel;
        menu.controlsPanel = controlsPanel;
        menu.newGameButton = newGame;
        menu.controlsButton = controls;
        menu.quitButton = quit;

        EditorSceneManager.SaveScene(scene, MainMenuScene);
        Debug.Log("[Menu] main menu scene rebuilt");
    }

    public static EventSystem AddEventSystem()
    {
        GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        return go.GetComponent<EventSystem>();
    }

    static void BuildControlsPanel()
    {
        GameObject root = Stretch(new GameObject("ControlsPanel", typeof(RectTransform)));
        root.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.85f);

        Label("Title", root.transform, "CONTROLS", 64, Color.white, new Vector2(0.5f, 0.85f), new Vector2(800f, 100f));
        ControlsPanel panel = root.AddComponent<ControlsPanel>();
        panel.actionColumn = Column("Actions", root.transform, 0.30f);
        panel.keyboardColumn = Column("KeyboardMouse", root.transform, 0.52f);
        panel.gamepadColumn = Column("Gamepad", root.transform, 0.72f);

        GameObject back = ButtonColumn("Back", root.transform, new Vector2(0.5f, 0.12f));
        panel.backButton = MakeButton(back.transform, "Back");

        PrefabUtility.SaveAsPrefabAsset(root, ControlsPath);
        Object.DestroyImmediate(root);
    }

    static void BuildPauseMenu()
    {
        GameObject root = Canvas("PauseMenu", 10);
        PauseMenu menu = root.AddComponent<PauseMenu>();

        GameObject panel = Stretch(new GameObject("Panel", typeof(RectTransform)));
        panel.transform.SetParent(root.transform, false);
        panel.AddComponent<Image>().color = PanelColor;
        Label("Title", panel.transform, "PAUSED", 80, Color.white, new Vector2(0.5f, 0.72f), new Vector2(800f, 120f));
        GameObject buttons = ButtonColumn("Buttons", panel.transform, new Vector2(0.5f, 0.4f));
        menu.panel = panel;
        menu.resumeButton = MakeButton(buttons.transform, "Resume");
        menu.restartButton = MakeButton(buttons.transform, "Restart from Checkpoint");
        menu.controlsButton = MakeButton(buttons.transform, "Controls");
        menu.mainMenuButton = MakeButton(buttons.transform, "Quit to Main Menu");
        menu.quitButton = MakeButton(buttons.transform, "Quit Game");
        menu.controlsPanel = InstantiateControls(root.transform);

        PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "PauseMenu.prefab");
        Object.DestroyImmediate(root);
    }

    static void BuildVictory()
    {
        GameObject root = Canvas("VictoryScreen", 20);
        VictoryScreen screen = root.AddComponent<VictoryScreen>();

        GameObject panel = Stretch(new GameObject("Panel", typeof(RectTransform)));
        panel.transform.SetParent(root.transform, false);
        panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.85f);
        Label("Label", panel.transform, "VICTORY", 120, Gold, new Vector2(0.5f, 0.62f), new Vector2(1400f, 160f));
        GameObject buttons = ButtonColumn("Buttons", panel.transform, new Vector2(0.5f, 0.36f));
        screen.panel = panel;
        screen.mainMenuButton = MakeButton(buttons.transform, "Return to Main Menu");
        screen.quitButton = MakeButton(buttons.transform, "Quit");

        PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "VictoryScreen.prefab");
        Object.DestroyImmediate(root);
    }

    // sits below the interact prompt
    static void BuildBossHealthBar()
    {
        GameObject root = new GameObject("BossHealthBar", typeof(RectTransform));
        RectTransform rt = root.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 36f);
        rt.sizeDelta = new Vector2(900f, 56f);
        BossHealthBar bar = root.AddComponent<BossHealthBar>();

        GameObject content = Stretch(new GameObject("Content", typeof(RectTransform)));
        content.transform.SetParent(root.transform, false);
        bar.root = content;
        bar.nameLabel = Label("Name", content.transform, bar.bossName, 30, Color.white, new Vector2(0.5f, 1f), new Vector2(900f, 36f));
        bar.nameLabel.rectTransform.pivot = new Vector2(0.5f, 1f);
        bar.nameLabel.alignment = TextAlignmentOptions.BottomLeft;

        GameObject back = new GameObject("Bar", typeof(RectTransform));
        back.transform.SetParent(content.transform, false);
        RectTransform backRt = back.GetComponent<RectTransform>();
        backRt.anchorMin = new Vector2(0f, 0f);
        backRt.anchorMax = new Vector2(1f, 0f);
        backRt.pivot = new Vector2(0.5f, 0f);
        backRt.sizeDelta = new Vector2(0f, 18f);
        back.AddComponent<Image>().color = PanelColor;

        GameObject fill = Stretch(new GameObject("Fill", typeof(RectTransform)));
        fill.transform.SetParent(back.transform, false);
        fill.GetComponent<RectTransform>().pivot = new Vector2(0f, 0.5f);
        fill.AddComponent<Image>().color = Accent;
        bar.healthFill = fill.GetComponent<RectTransform>();

        PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "BossHealthBar.prefab");
        Object.DestroyImmediate(root);
    }

    static ControlsPanel InstantiateControls(Transform parent)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ControlsPath);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        return go.GetComponent<ControlsPanel>();
    }

    // same canvas setup as the HUD
    static GameObject Canvas(string name, int sortOrder)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortOrder;
        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        return go;
    }

    static GameObject Stretch(GameObject go)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        return go;
    }

    // TextMeshPro (SDF) so text stays sharp at any resolution
    static TextMeshProUGUI Label(string name, Transform parent, string text, int size, Color color, Vector2 anchor, Vector2 box)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.sizeDelta = box;
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.font = font;
        t.fontSize = size;
        t.color = color;
        t.text = text;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        return t;
    }

    static TextMeshProUGUI Column(string name, Transform parent, float x)
    {
        TextMeshProUGUI t = Label(name, parent, name, 30, Color.white, new Vector2(x, 0.45f), new Vector2(380f, 560f));
        t.rectTransform.pivot = new Vector2(0f, 0.5f);
        t.alignment = TextAlignmentOptions.TopLeft;
        t.lineSpacing = 15f; // TMP: extra spacing in hundredths of an em
        return t;
    }

    static GameObject ButtonColumn(string name, Transform parent, Vector2 anchor)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.sizeDelta = new Vector2(520f, 400f);
        VerticalLayoutGroup layout = go.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 14f;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        return go;
    }

    static Button MakeButton(Transform parent, string text)
    {
        GameObject go = new GameObject(text.Replace(" ", ""), typeof(RectTransform));
        go.transform.SetParent(parent, false);
        go.AddComponent<LayoutElement>().preferredHeight = 64f;
        Image image = go.AddComponent<Image>();
        Button button = go.AddComponent<Button>();
        // white image so the tint is the colour; selected (gamepad) is the HUD's red
        ColorBlock colors = button.colors;
        colors.normalColor = PanelColor;
        colors.highlightedColor = new Color(0.3f, 0.3f, 0.3f, 0.9f);
        colors.selectedColor = new Color(Accent.r, Accent.g, Accent.b, 0.9f);
        colors.pressedColor = new Color(0.85f, 0.15f, 0.15f, 1f);
        colors.fadeDuration = 0.05f;
        button.colors = colors;
        button.targetGraphic = image;

        TextMeshProUGUI label = Label("Label", go.transform, text, 34, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero);
        Stretch(label.gameObject);
        return button;
    }
}
