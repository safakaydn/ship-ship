using UnityEngine;
using UnityEngine.UI;

// Shows the Dock button while the ship can dock, and hides the wheel and throttle while it isn't sailing.
public class DockingUI : MonoBehaviour
{
    [SerializeField] ShipDocking ship;
    [SerializeField] Button dockButton;
    [SerializeField] GameObject[] sailingControls;

    void Awake()
    {
        dockButton.onClick.AddListener(ship.Dock);
    }

    void Update()
    {
        dockButton.gameObject.SetActive(ship.DockInReach != null);

        foreach (GameObject control in sailingControls)
            control.SetActive(ship.IsSailing);
    }
}
