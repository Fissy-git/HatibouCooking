using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuSelect : MonoBehaviour
{
    [SerializeField] 
    private Image fadeImage;

    [SerializeField] 
    private float fadeDuration = 1.0f;

    [SerializeField] 
    private MenuSelectAudio menuSelectAudio;

  
    public void SelectMenu1()
    {
        menuSelectAudio.MenuSelectSEPlay(0); 
        StartCoroutine(LoadSceneWithWait1());
        StartCoroutine(Fade(0f, 1f));
    }

    private IEnumerator LoadSceneWithWait1()
    {
        yield return new WaitForSeconds(1.0f);
        SceneManager.LoadScene("Menu1");
    }


    public void SelectMenu2()
    {
        menuSelectAudio.MenuSelectSEPlay(0);
        StartCoroutine(LoadSceneWithWait2());
        StartCoroutine(Fade(0f, 1f));
    }

    private IEnumerator LoadSceneWithWait2()
    {
        yield return new WaitForSeconds(1.0f);
        SceneManager.LoadScene("Menu2");
    }
    public void SelectMenu3()
    {
        menuSelectAudio.MenuSelectSEPlay(0);
        StartCoroutine(LoadSceneWithWait3());
        StartCoroutine(Fade(0f, 1f));
    }

    private IEnumerator LoadSceneWithWait3()
    {
        yield return new WaitForSeconds(1.0f);
        SceneManager.LoadScene("Menu3");
    }




    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        if (fadeImage == null) yield break;

        fadeImage.gameObject.SetActive(true);
        float elapsed = 0f;
        Color color = fadeImage.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            color.a = Mathf.Lerp(startAlpha, endAlpha, t);
            fadeImage.color = color;
            yield return null;
        }

        color.a = endAlpha;
        fadeImage.color = color;

        if (Mathf.Approximately(endAlpha, 0f))
        {
            fadeImage.gameObject.SetActive(false);
        }
    }
}
