using System.Collections;
using UnityEngine;

// Knows whether the ship can dock, and sails it into place by itself.
[RequireComponent(typeof(Rigidbody), typeof(ShipMovement))]
public class ShipDocking : MonoBehaviour
{
    [Header("When the ship can dock")]
    [Tooltip("How close the ship must be to a dock point, in metres.")]
    [SerializeField] float dockDistance = 15;
    [Tooltip("The ship must be slower than this, in metres per second.")]
    [SerializeField] float maxDockSpeed = 4;
    [Tooltip("After leaving, the ship must sail this far before it can dock again, in metres.")]
    [SerializeField] float redockDistance = 5;

    [Header("Sailing into place")]
    [Tooltip("Metres per second.")]
    [SerializeField] float sailSpeed = 6;
    [Tooltip("Degrees per second.")]
    [SerializeField] float turnSpeed = 80;
    [Tooltip("How far beside the dock point the ship turns before it slides in, in metres.")]
    [SerializeField] float turningRoom = 4;
    [Tooltip("How far out to sea from the dock point the ship goes around the end of the dock, in metres.")]
    [SerializeField] float clearOfDock = 12;

    // The ship is 8 m long, so it needs this much free space around its centre to turn.
    const float TurningRadius = 4.5f;

    Rigidbody body;
    ShipMovement movement;
    DockPoint[] docks;
    Vector3 velocity;
    Vector3 leftFrom;
    bool justLeft;

    // The dock the ship can use right now, or null.
    public DockPoint DockInReach { get; private set; }

    // False from the moment the ship starts docking until it leaves again.
    public bool IsSailing { get; private set; } = true;

    // The dock the ship rests at, or null.
    public DockPoint DockedAt { get; private set; }
    public bool IsDocked => DockedAt != null;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        movement = GetComponent<ShipMovement>();
        docks = FindObjectsByType<DockPoint>();
    }

    void Update()
    {
        // Dock and Leave are in the same place on screen, so a double tap must not dock again.
        if (justLeft && Vector3.Distance(transform.position, leftFrom) > redockDistance)
            justLeft = false;

        bool canDock = IsSailing && !justLeft && body.linearVelocity.magnitude < maxDockSpeed;
        DockInReach = canDock ? FindDockInReach() : null;
    }

    public void Dock()
    {
        if (DockInReach != null)
            StartCoroutine(SailIn(DockInReach));
    }

    public void Leave()
    {
        if (!IsDocked)
            return;

        DockedAt = null;
        IsSailing = true;
        justLeft = true;
        leftFrom = transform.position;

        body.isKinematic = false;
        movement.enabled = true;
    }

    DockPoint FindDockInReach()
    {
        DockPoint nearest = null;
        float nearestDistance = dockDistance;

        foreach (DockPoint dock in docks)
        {
            float distance = Vector3.Distance(transform.position, dock.transform.position);
            if (distance < nearestDistance)
            {
                nearest = dock;
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    IEnumerator SailIn(DockPoint dockPoint)
    {
        Transform dock = dockPoint.transform;

        IsSailing = false;
        velocity = body.linearVelocity;
        movement.enabled = false;
        body.isKinematic = true; // From here this script moves the ship, not physics.

        // Where the ship is, seen from the dock point: x is away from the dock, z is out to sea.
        Vector3 start = dock.InverseTransformPoint(body.position);
        bool behindDock = start.x < -2;
        bool inFrontOfDock = start.z > 5 && start.x < turningRoom;

        // Go around the end of the dock instead of through it.
        if (behindDock || inFrontOfDock)
        {
            float outAtSea = Mathf.Max(start.z, clearOfDock);

            if (behindDock)
                yield return SailTo(dock.TransformPoint(start.x, 0, outAtSea), null);

            yield return SailTo(dock.TransformPoint(turningRoom, 0, outAtSea), null);
        }

        // Turn to face the sea where there is room, then slide in sideways.
        yield return SailTo(dock.TransformPoint(turningRoom, 0, 0), dock);
        yield return SailTo(dock.position, dock);

        body.MovePosition(dock.position);
        body.MoveRotation(dock.rotation);
        DockedAt = dockPoint;
    }

    // Faces the same way as faceLike. Without it, the ship faces where it is going and passes the point without stopping.
    IEnumerator SailTo(Vector3 point, Transform faceLike)
    {
        bool stopHere = faceLike != null;
        float closeEnough = stopHere ? 0.05f : 1.5f;

        while (true)
        {
            yield return new WaitForFixedUpdate();

            Vector3 toPoint = point - body.position;
            bool arrived = toPoint.magnitude < closeEnough;

            if (arrived && !stopHere)
                yield break;

            Quaternion heading = stopHere ? faceLike.rotation : Quaternion.LookRotation(toPoint);
            if (arrived && Quaternion.Angle(body.rotation, heading) < 1)
                yield break;

            body.MovePosition(Vector3.SmoothDamp(body.position, point, ref velocity, 0.6f, sailSpeed, Time.fixedDeltaTime));

            if (HasRoomToTurn())
                body.MoveRotation(Quaternion.RotateTowards(body.rotation, heading, turnSpeed * Time.fixedDeltaTime));
        }
    }

    bool HasRoomToTurn()
    {
        foreach (Collider other in Physics.OverlapSphere(body.position, TurningRadius))
        {
            if (other.attachedRigidbody != body)
                return false;
        }

        return true;
    }
}
