using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class ResultDataTransition : MonoBehaviour
{


    private float finalError = 5678f;

    private float finalWaste = 9012f;

    



    private int _score;
    private int _error;

    private int _waste;

    void Start()
    {
        ResultData.Score = 0;
        ResultData.Error = 0;
        ResultData.Waste = 0;

        StartCoroutine(WaitAndStart());

    }
    IEnumerator WaitAndStart()
    {
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(ScoreCountUp());
    }

    IEnumerator ScoreCountUp()
    {
        while (_score < HeatControlResult.HCscore)
        {

            if (_score < HeatControlResult.HCscore)
            {
                if (_score + 1000 <= HeatControlResult.HCscore)
                {
                    _score += 1000;
                    ResultData.Score = _score;
                    yield return new WaitForSeconds(0.2f);
                }

                else if (_score + 100 <= HeatControlResult.HCscore)
                {
                    _score += 100;
                    ResultData.Score = _score;
                    yield return new WaitForSeconds(0.2f);
                }
                else if (_score + 10 <= HeatControlResult.HCscore)
                {
                    _score += 10;
                    ResultData.Score = _score;
                    yield return new WaitForSeconds(0.2f);
                }

                else if (_score + 1 <= HeatControlResult.HCscore)
                {
                    _score += 1;
                    ResultData.Score = _score;
                    yield return new WaitForSeconds(0.2f);
                }
            }
        }
        StartCoroutine(ErrorCountUp());
    }
    IEnumerator ErrorCountUp()
    {
        while (_error < finalError)
        {

            if (_error < finalError)
            {
                if (_error + 1000 <= finalError)
                {
                    _error += 1000;
                    ResultData.Error = _error;
                    yield return new WaitForSeconds(0.2f);
                }

                else if (_error + 100 <= finalError)
                {
                    _error += 100;
                    ResultData.Error = _error;
                    yield return new WaitForSeconds(0.2f);
                }
                else if (_error + 10 <= finalError)
                {
                    _error += 10;
                    ResultData.Error = _error;
                    yield return new WaitForSeconds(0.2f);
                }

                else if (_error + 1 <= finalError)
                {
                    _error += 1;
                    ResultData.Error = _error;
                    yield return new WaitForSeconds(0.2f);
                }
            }
        }
        StartCoroutine(WasteCountUp());
    }
    IEnumerator WasteCountUp()
    {
        while (_waste < finalWaste)
        {
            if (_waste < finalWaste)
            {
                if (_waste + 1000 <= finalWaste)
                {
                    _waste += 1000;
                    ResultData.Waste = _waste;
                    yield return new WaitForSeconds(0.2f);
                }
                else if (_waste + 100 <= finalWaste)
                {
                    _waste += 100;
                    ResultData.Waste = _waste;
                    yield return new WaitForSeconds(0.2f);
                }
                else if (_waste + 10 <= finalWaste)
                {
                    _waste += 10;
                    ResultData.Waste = _waste;
                    yield return new WaitForSeconds(0.2f);
                }
                else if (_waste + 1 <= finalWaste)
                {
                    _waste += 1;
                    ResultData.Waste = _waste;
                    yield return new WaitForSeconds(0.2f);
                }
            }
        }
    }
}

