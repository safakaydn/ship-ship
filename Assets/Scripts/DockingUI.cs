using UnityEngine;

// Shows the Dock button while the ship can dock. Tapping it does nothing yet.
public class DockingUI : MonoBehaviour
{
    [SerializeField] ShipDocking ship;
    [SerializeField] GameObject dockButton;

    void Update()
    {
        dockButton.SetActive(ship.DockInReach != null);
    }
}
