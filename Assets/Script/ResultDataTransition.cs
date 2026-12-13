using UnityEngine;
using UnityEngine.InputSystem;

public class ResultDataTransition : MonoBehaviour
{


    private int finalScore = 2000;
   
    private float finalError = 2000f;

    private float finalWaste = 2000f;

    private bool isScore =false;

    private bool isError = false;

    private bool isWaste = false;
    void Update()
    {
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Debug.Log("Space pressed");
            isScore = true;
        }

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
    
  
}

