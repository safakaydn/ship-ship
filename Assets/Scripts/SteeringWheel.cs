using UnityEngine;
using UnityEngine.EventSystems;

// The on-screen wheel. Drag it round to steer. It turns back to the centre when you let go.
public class SteeringWheel : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Tooltip("How far the wheel turns each way, in degrees.")]
    [SerializeField] float maxAngle = 120;
    [Tooltip("Degrees per second when it turns back to the centre.")]
    [SerializeField] float returnSpeed = 360;

    float angle;
    float fingerAngle;
    int fingerId;
    bool held;

    // -1 is fully left, 1 is fully right.
    public float Value => angle / maxAngle;

    public void OnPointerDown(PointerEventData finger)
    {
        // The newest finger always takes over, so a lost touch can't block the wheel.
        held = true;
        fingerId = finger.pointerId;
        fingerAngle = AngleOf(finger);
    }

    public void OnDrag(PointerEventData finger)
    {
        if (!held || finger.pointerId != fingerId)
            return;

        float newFingerAngle = AngleOf(finger);
        float turned = Mathf.DeltaAngle(fingerAngle, newFingerAngle);
        angle = Mathf.Clamp(angle + turned, -maxAngle, maxAngle);
        fingerAngle = newFingerAngle;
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

    void OnDisable()
    {
        held = false;
        angle = 0;
    }

    void Update()
    {
        if (!held)
            angle = Mathf.MoveTowards(angle, 0, returnSpeed * Time.deltaTime);

        transform.localRotation = Quaternion.Euler(0, 0, -angle);
    }

    // Where the finger is around the wheel's centre: 0 is up, 90 is right.
    float AngleOf(PointerEventData finger)
    {
        Vector2 centre = RectTransformUtility.WorldToScreenPoint(finger.pressEventCamera, transform.position);
        Vector2 fromCentre = finger.position - centre;
        return Mathf.Atan2(fromCentre.x, fromCentre.y) * Mathf.Rad2Deg;
    }
}
