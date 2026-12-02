using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class BackMenuSelect : MonoBehaviour
{
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 1.0f;
    public void BackToMenuSelect()
    {
        StartCoroutine(LoadSceneWithWait1());
        StartCoroutine(Fade(0f, 1f));
    }
    private IEnumerator LoadSceneWithWait1()
    {
        yield return new WaitForSeconds(1.0f);
        SceneManager.LoadScene("MenuSelect");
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
