using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuMethod : MonoBehaviour
{
   public void StartButton()
    {
    SceneManager.LoadScene("Level1");
    }



    public void QuitButton()
    {
        Application.Quit();
    }
}

