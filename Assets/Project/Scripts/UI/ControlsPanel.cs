using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Lists the bindings of the Player and Menu maps, read from the Input Actions asset, per control scheme.
// Back (or UI Cancel: Esc / gamepad B) closes it.
public class ControlsPanel : MonoBehaviour
{
    public TMP_Text actionColumn;
    public TMP_Text keyboardColumn;
    public TMP_Text gamepadColumn;
    public Button backButton;

    public bool IsOpen => gameObject.activeSelf;
    public event Action Closed;

    void Awake()
    {
        backButton.onClick.AddListener(Close);
        Fill();
    }

    void Fill()
    {
        using var controls = new PlayerControls();
        var actions = new StringBuilder("Action\n\n");
        var keyboard = new StringBuilder("Keyboard & Mouse\n\n");
        var gamepad = new StringBuilder("Gamepad\n\n");
        foreach (InputActionMap map in controls.asset.actionMaps)
        {
            foreach (InputAction action in map.actions)
            {
                actions.AppendLine(SplitWords(action.name));
                keyboard.AppendLine(Bindings(action, "Keyboard&Mouse"));
                gamepad.AppendLine(Bindings(action, "Gamepad"));
            }
        }
        actionColumn.text = actions.ToString();
        keyboardColumn.text = keyboard.ToString();
        gamepadColumn.text = gamepad.ToString();
    }

    static string Bindings(InputAction action, string group)
    {
        string text = action.GetBindingDisplayString(InputBinding.MaskByGroup(group));
        // mouse delta just reads "Delta"
        return text == "Delta" ? "Mouse" : text;
    }

    // "LockOn" -> "Lock On"
    static string SplitWords(string name)
    {
        var sb = new StringBuilder();
        foreach (char c in name)
        {
            if (char.IsUpper(c) && sb.Length > 0) sb.Append(' ');
            sb.Append(c);
        }
        return sb.ToString();
    }

    public void Open()
    {
        gameObject.SetActive(true);
        EventSystem.current.SetSelectedGameObject(backButton.gameObject);
    }

    public void Close()
    {
        gameObject.SetActive(false);
        Closed?.Invoke();
    }

    void Update()
    {
        var module = (InputSystemUIInputModule)EventSystem.current.currentInputModule;
        if (module.cancel.action.WasPerformedThisFrame())
        {
            Close();
            return;
        }
        // a mouse click on empty space clears the selection, which would leave the gamepad stuck
        if (EventSystem.current.currentSelectedGameObject == null)
            EventSystem.current.SetSelectedGameObject(backButton.gameObject);
    }
}
