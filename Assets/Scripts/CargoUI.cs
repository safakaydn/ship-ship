using TMPro;
using UnityEngine;

// Shows the gold and the used cargo space at the top left.
public class CargoUI : MonoBehaviour
{
    [SerializeField] ShipCargo ship;
    [SerializeField] TMP_Text goldText;
    [SerializeField] TMP_Text cargoText;

    int shownGold = -1;
    int shownCargo = -1;

    void Update()
    {
        // Text is slow to redraw, so only do it when a number changes.
        if (ship.Gold != shownGold)
        {
            shownGold = ship.Gold;
            goldText.text = shownGold.ToString();
        }

        if (ship.UsedSpace != shownCargo)
        {
            shownCargo = ship.UsedSpace;
            cargoText.text = $"{shownCargo}/{ship.Space}";
        }
    }
}
