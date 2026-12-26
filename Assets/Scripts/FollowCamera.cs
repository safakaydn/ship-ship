using UnityEngine;

// Keeps the camera behind the ship and swings it around gently when the ship turns.
public class FollowCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [Tooltip("Metres behind the target.")]
    [SerializeField] float distance = 14;
    [Tooltip("Metres above the target.")]
    [SerializeField] float height = 7;
    [Tooltip("Degrees the camera looks down.")]
    [SerializeField] float lookDown = 12;
    [Tooltip("Roughly how many seconds the camera takes to catch up with a turn.")]
    [SerializeField] float turnDelay = 0.6f;

    float heading;
    float headingSpeed;

    void Start()
    {
        heading = target.eulerAngles.y;
    }

    // LateUpdate runs after the ship has moved, so the camera never trails a frame behind.
    void LateUpdate()
    {
        heading = Mathf.SmoothDampAngle(heading, target.eulerAngles.y, ref headingSpeed, turnDelay);

        Vector3 back = Quaternion.Euler(0, heading, 0) * Vector3.back;
        transform.position = target.position + back * distance + Vector3.up * height;
        transform.rotation = Quaternion.Euler(lookDown, heading, 0);
    }
}
