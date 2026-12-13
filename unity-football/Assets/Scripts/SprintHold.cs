using UnityEngine;
using UnityEngine.EventSystems;

public class SprintHold : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    private FootballMatch match;

    private void Awake()
    {
        match = FindObjectOfType<FootballMatch>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (match != null) match.SetSprint(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (match != null) match.SetSprint(false);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (match != null) match.SetSprint(false);
    }
}
