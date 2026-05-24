using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonBounce : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private float pressedScale = 0.94f;
    [SerializeField] private float speed = 14f;

    private RectTransform rect;
    private Vector3 targetScale = Vector3.one;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (rect == null)
        {
            return;
        }

        rect.localScale = Vector3.Lerp(rect.localScale, targetScale, Time.unscaledDeltaTime * speed);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = new Vector3(pressedScale, pressedScale, 1f);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = Vector3.one;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = Vector3.one;
    }
}
