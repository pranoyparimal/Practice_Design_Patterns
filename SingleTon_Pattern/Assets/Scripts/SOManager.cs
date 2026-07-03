using UnityEngine;
using UnityEngine.SceneManagement;


[CreateAssetMenu (fileName = "Game Manager", menuName = "Scriptable Objects/Game Manager")]
public class SOManager : ScriptableSingleton<SOManager>
{
    public int score = 0;
    public int startingLevel = 1;

    public void StartGame()
    {
        Debug.Log("New Game has Started with SO Manager ...");
        SceneManager.LoadScene(startingLevel);
    }
}
