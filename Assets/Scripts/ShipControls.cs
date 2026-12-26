using UnityEngine;
using UnityEngine.InputSystem;

// Sends the on-screen wheel and throttle to the ship.
// While a key is down, W/S and A/D are used instead, for testing in the editor.
public class ShipControls : MonoBehaviour
{
    [SerializeField] ShipMovement ship;
    [SerializeField] SteeringWheel wheel;
    [SerializeField] ThrottleLever throttle;

    void Update()
    {
        ship.Steering = wheel.Value;
        ship.Throttle = throttle.Value;

        // Phones usually have no keyboard.
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.aKey.isPressed || keyboard.dKey.isPressed)
            ship.Steering = keyboard.dKey.value - keyboard.aKey.value;

        if (keyboard.wKey.isPressed || keyboard.sKey.isPressed)
            ship.Throttle = keyboard.wKey.value - keyboard.sKey.value;
    }
}
