using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Hotpot : MonoBehaviour
{
    private int add = 0;
    void OnTriggerEnter2D(Collider2D other)
    {
            Destroy(other.gameObject);
            add += 1;
    }

    private void Update()
    {
        if(add == 3)
        {
            StartCoroutine("LoadScene");
        }
    }

    private IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("ResultScene");
    }
}