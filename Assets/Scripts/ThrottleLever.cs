using UnityEngine;
using UnityEngine.EventSystems;

// The on-screen throttle. Slide the handle up to go and to the bottom to reverse. It stays where you leave it.
public class ThrottleLever : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] RectTransform track;
    [SerializeField] RectTransform handle;
    [Tooltip("Where stop is on the track. 0 is the bottom, 1 is the top.")]
    [SerializeField, Range(0.1f, 0.9f)] float stopPosition = 0.25f;
    [Tooltip("The handle jumps to stop when it is this close.")]
    [SerializeField, Range(0, 0.1f)] float stopSnap = 0.05f;

    float position;
    int fingerId;
    bool held;

    // -1 is full reverse, 0 is stop, 1 is full speed.
    public float Value
    {
        get
        {
            float fromStop = position - stopPosition;
            return fromStop > 0 ? fromStop / (1 - stopPosition) : fromStop / stopPosition;
        }
    }

    void Awake()
    {
        MoveHandle(stopPosition);
    }

    public void OnPointerDown(PointerEventData finger)
    {
        // The newest finger always takes over, so a lost touch can't block the throttle.
        held = true;
        fingerId = finger.pointerId;
        Follow(finger);
    }

    public void OnDrag(PointerEventData finger)
    {
        if (held && finger.pointerId == fingerId)
            Follow(finger);
    }

    public void OnPointerUp(PointerEventData finger)
    {
        if (finger.pointerId == fingerId)
            held = false;
    }

    // A phone call or switching apps can end a touch without OnPointerUp.
    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            held = false;
    }

    // Hidden while docked, so it is back at stop when the ship leaves.
    void OnDisable()
    {
        held = false;
        MoveHandle(stopPosition);
    }

    void Follow(PointerEventData finger)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(track, finger.position, finger.pressEventCamera, out Vector2 point);
        float newPosition = Mathf.InverseLerp(track.rect.yMin, track.rect.yMax, point.y);

        if (Mathf.Abs(newPosition - stopPosition) < stopSnap)
            newPosition = stopPosition;

        MoveHandle(newPosition);
    }

    void MoveHandle(float newPosition)
    {
        position = newPosition;
        handle.anchorMin = new Vector2(0.5f, position);
        handle.anchorMax = new Vector2(0.5f, position);
        handle.anchoredPosition = Vector2.zero;
    }
}
