using UnityEngine;

public static class AppQuit
{
    // Application.Quit does nothing in the editor
    public static void Quit()
    {
        Debug.Log("[Menu] quit");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
