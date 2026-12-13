using UnityEngine;
using UnityEngine.EventSystems;

public class TouchJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform Knob;
    public float Range = 48f;

    private RectTransform root;
    private FootballMatch match;

    private void Awake()
    {
        root = transform as RectTransform;
        match = FindObjectOfType<FootballMatch>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (root == null || Knob == null || match == null) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(root, eventData.position, eventData.pressEventCamera, out var localPoint)) return;
        var half = root.rect.size * 0.5f;
        var axis = new Vector2(localPoint.x / half.x, localPoint.y / half.y);
        axis = Vector2.ClampMagnitude(axis, 1f);
        Knob.anchoredPosition = axis * Range;
        match.SetMove(axis);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (Knob != null) Knob.anchoredPosition = Vector2.zero;
        if (match != null) match.SetMove(Vector2.zero);
    }
}
