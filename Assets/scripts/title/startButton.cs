using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class start : MonoBehaviour
{
    public void GameStart()
    {
        Debug.Log("スタート");
        SceneManager.LoadScene("MenuSelect");
    }
}
