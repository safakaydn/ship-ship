using UnityEngine;

// Sails the ship. Something else, like the keyboard, sets Throttle and Steering.
[RequireComponent(typeof(Rigidbody))]
public class ShipMovement : MonoBehaviour
{
    [Header("Speed (metres per second)")]
    [SerializeField] float maxSpeed = 10;
    [SerializeField] float reverseSpeed = 3;
    [Tooltip("Speed gained each second while the throttle is on.")]
    [SerializeField] float acceleration = 2;
    [Tooltip("Speed lost each second while gliding with the throttle off.")]
    [SerializeField] float glideSlowdown = 1.5f;

    [Header("Turning")]
    [Tooltip("Degrees per second with the wheel fully turned.")]
    [SerializeField] float turnSpeed = 25;
    [Tooltip("How quickly the turn builds up and fades, in degrees per second, each second.")]
    [SerializeField] float turnAcceleration = 40;
    [Tooltip("Below this speed the ship turns more slowly. Standing still, it can't turn.")]
    [SerializeField] float fullTurnSpeed = 4;

    Rigidbody body;
    float throttle;
    float steering;
    float currentTurn;

    // -1 is full reverse, 0 is stop, 1 is full speed.
    public float Throttle
    {
        get => throttle;
        set => throttle = Mathf.Clamp(value, -1, 1);
    }

    // -1 is fully left, 1 is fully right.
    public float Steering
    {
        get => steering;
        set => steering = Mathf.Clamp(value, -1, 1);
    }

    void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        currentTurn = 0;
    }

    void FixedUpdate()
    {
        float speed = Vector3.Dot(body.linearVelocity, transform.forward);

        Sail(speed);
        Turn(speed);
    }

    void Sail(float speed)
    {
        float targetSpeed = throttle * (throttle > 0 ? maxSpeed : reverseSpeed);
        float change = throttle == 0 ? glideSlowdown : acceleration;

        speed = Mathf.MoveTowards(speed, targetSpeed, change * Time.fixedDeltaTime);
        body.linearVelocity = transform.forward * speed;
    }

    void Turn(float speed)
    {
        // Negative when reversing, so the ship swings the other way, like a real boat.
        float grip = Mathf.Clamp(speed / fullTurnSpeed, -1, 1);
        float targetTurn = steering * turnSpeed * grip;

        currentTurn = Mathf.MoveTowards(currentTurn, targetTurn, turnAcceleration * Time.fixedDeltaTime);
        body.angularVelocity = Vector3.up * (currentTurn * Mathf.Deg2Rad);
    }
}
