using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinTube : MonoBehaviour
{
    public GameObject winWindow;

    public void OnTriggerEnter(Collider other)
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        winWindow.SetActive(true);
    }

    public void RestartScene()
    {
        winWindow.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(1);
        Time.timeScale = 1f;
    }

    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
