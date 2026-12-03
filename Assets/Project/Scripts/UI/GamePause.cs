using Unity.Cinemachine;
using UnityEngine;

// Freezes gameplay for the pause menu and the end-of-demo screen: stops time, gameplay input,
// camera look, and frees the cursor (CursorLock locks it again when re-enabled).
public class GamePause : MonoBehaviour
{
    public PlayerInputHandler playerInput;
    public CinemachineInputAxisController lookInput;
    public CursorLock cursorLock;

    public bool Paused { get; private set; }

    public void SetPaused(bool paused)
    {
        Paused = paused;
        Time.timeScale = paused ? 0f : 1f;
        playerInput.enabled = !paused;
        lookInput.enabled = !paused;
        cursorLock.enabled = !paused;
    }

    void OnDestroy()
    {
        // leaving the scene from a menu would otherwise carry timeScale 0 into the next one
        Time.timeScale = 1f;
    }
}
