using UnityEngine;
using UnityEngine.EventSystems;

public class start : MonoBehaviour,IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("スタート");

    }
}
