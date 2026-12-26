using UnityEngine;
using UnityEngine.InputSystem;

// Steers the ship with W/S and A/D, for testing in the editor.
[RequireComponent(typeof(ShipMovement))]
public class ShipKeyboardInput : MonoBehaviour
{
    ShipMovement ship;

    void Awake()
    {
        ship = GetComponent<ShipMovement>();
    }

    void Update()
    {
        // Phones usually have no keyboard.
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        ship.Throttle = keyboard.wKey.value - keyboard.sKey.value;
        ship.Steering = keyboard.dKey.value - keyboard.aKey.value;
    }
}
