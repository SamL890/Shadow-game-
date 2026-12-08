using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuMethod : MonoBehaviour
{
   public void StartButton(string sceneName)
    {
    SceneManager.LoadScene("scenename");
    }



    public void QuitButton()
    {
        Debug.Log("Quit the game!");
        Application.Quit();
    }
}

