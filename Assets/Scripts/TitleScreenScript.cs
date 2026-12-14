using NaughtyAttributes;
using UnityEngine;
using UnityEngine.SceneManagement;
public class TitleScreenScript : MonoBehaviour
{
    [Scene] public string levelO;
    [Scene] public string levelI;

    public void startGame() => SceneManager.LoadScene(levelO);

    public void startCred() => SceneManager.LoadScene(levelI);
    public void exitGame() => Application.Quit();
}
