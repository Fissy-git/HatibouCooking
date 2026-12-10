using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class start : MonoBehaviour
{
    public void startButtan()
    {
        Debug.Log("スタート");
        SceneManager.LoadScene("MenuSelect");
    }
}
