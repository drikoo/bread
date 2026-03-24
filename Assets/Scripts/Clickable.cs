using UnityEngine;
using UnityEngine.EventSystems;

public class ClickAble : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log(gameObject.name + " 被点击了！");
    }
}