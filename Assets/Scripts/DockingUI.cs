using UnityEngine;
using UnityEngine.UI;

// Shows the Dock and Leave buttons when they can be used, and the wheel and throttle only while sailing.
public class DockingUI : MonoBehaviour
{
    [SerializeField] ShipDocking ship;
    [SerializeField] Button dockButton;
    [SerializeField] Button leaveButton;
    [SerializeField] GameObject[] sailingControls;

    void Awake()
    {
        dockButton.onClick.AddListener(ship.Dock);
        leaveButton.onClick.AddListener(ship.Leave);
    }

    void Update()
    {
        dockButton.gameObject.SetActive(ship.DockInReach != null);
        leaveButton.gameObject.SetActive(ship.IsDocked);

        foreach (GameObject control in sailingControls)
            control.SetActive(ship.IsSailing);
    }
}
