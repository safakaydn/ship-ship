using UnityEngine;

// Knows whether the ship is close enough and slow enough to dock.
[RequireComponent(typeof(Rigidbody))]
public class ShipDocking : MonoBehaviour
{
    [Tooltip("How close the ship must be to a dock point, in metres.")]
    [SerializeField] float dockDistance = 15;
    [Tooltip("The ship must be slower than this, in metres per second.")]
    [SerializeField] float maxDockSpeed = 4;

    Rigidbody body;
    DockPoint[] docks;

    // The dock the ship can use right now, or null.
    public DockPoint DockInReach { get; private set; }

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        docks = FindObjectsByType<DockPoint>();
    }

    void Update()
    {
        bool slowEnough = body.linearVelocity.magnitude < maxDockSpeed;
        DockInReach = slowEnough ? FindDockInReach() : null;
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
}
