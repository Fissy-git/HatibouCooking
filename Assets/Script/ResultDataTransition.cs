using UnityEditor.Experimental.GraphView;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class ResultDataTransition : MonoBehaviour
{
<<<<<<< Updated upstream


    private int finalScore = 2000;
   
    private float finalError = 2000f;

    private float finalWaste = 2000f;

    private bool isScore =false;
=======
    private int finalScore = 1234;

    private float finalError = 5678f;

    private float finalWaste = 9012f;

    private bool isScore = false;
>>>>>>> Stashed changes

    private bool isError = false;

    private bool isWaste = false;

    private int _score;
    private int _error;

    private int _waste;

    void Start()
    {
        ResultData.Score = 0;
        ResultData.Error = 0;
        ResultData.Waste = 0;
    }
    void Update()
    {
<<<<<<< Updated upstream
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
=======
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isScore)
>>>>>>> Stashed changes
        {
            Debug.Log("Space pressed");
            isScore = true;
            StartCoroutine(ScoreCountUp());
        }

<<<<<<< Updated upstream
        if(isScore == true)
        {
            ResultData.Score += 1;
            Debug.Log("Score: " + ResultData.Score);
            if (ResultData.Score >= finalScore)
            {
                isScore = false;
                isError = true;
            }
        }


=======
>>>>>>> Stashed changes
        if (isError == true)
        {
            ResultData.Error += 1;
            if (ResultData.Error >= finalError)
            {
                isError = false;
                isWaste = true;
            }
        }


        if (isWaste == true)
        {
            ResultData.Waste += 1;
            if (ResultData.Waste >= finalWaste)
            {
                isWaste = false;
            }
        }
    }
<<<<<<< Updated upstream
    
  
=======
    IEnumerator ScoreCountUp()
    {
        while (_score < finalScore)
        {

            if (_score < finalScore)
            {
                if (_score + 1000 <= finalScore)
                {
                    _score += 1000;
                    ResultData.Score = _score;
                    yield return new WaitForSeconds(0.2f);
                }

                else if (_score + 100 <= finalScore)
                {
                    _score += 100;
                    ResultData.Score = _score;
                    yield return new WaitForSeconds(0.2f);
                }
                else if (_score + 10 <= finalScore)
                {
                    _score += 10;
                    ResultData.Score = _score;
                    yield return new WaitForSeconds(0.2f);
                }

                else if (_score + 1 <= finalScore)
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
>>>>>>> Stashed changes
}

