
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuContinue : MonoBehaviour
{
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LoadFirstScene()
    {
        SceneManager.LoadScene(4);
    }

    public void OnExitButton()
    {
        Application.Quit();
        Debug.Log("Выход из игры");
    }
}
