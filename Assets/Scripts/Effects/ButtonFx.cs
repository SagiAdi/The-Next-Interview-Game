using UnityEngine;
using UnityEngine.EventSystems;

// A button that grows a little under the mouse and sinks when it is pressed.
public class ButtonFx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private float target = 1f;
    private float current = 1f;

    public void OnPointerEnter(PointerEventData eventData)
    {
        target = 1.05f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        target = 1f;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        target = 0.95f;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        target = 1.05f;
    }

    private void OnDisable()
    {
        target = 1f;
        current = 1f;
        transform.localScale = Vector3.one;
    }

    private void Update()
    {
        if (Mathf.Approximately(current, target))
        {
            return;
        }

        current = Mathf.MoveTowards(current, target, Time.unscaledDeltaTime * 0.9f);
        transform.localScale = Vector3.one * current;
    }
}
