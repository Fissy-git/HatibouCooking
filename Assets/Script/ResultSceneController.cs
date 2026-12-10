using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultSceneController : MonoBehaviour
{
    public void ReturnToTitle()
    {
        SceneManager.LoadScene("Title");
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MenuSelect");
    }
}