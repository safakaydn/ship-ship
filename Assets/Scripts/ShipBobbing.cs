using UnityEngine;

// Rocks the ship's model gently on the water. Only the look moves, not the ship itself.
public class ShipBobbing : MonoBehaviour
{
    [SerializeField] Transform model;
    [Tooltip("Metres up and down.")]
    [SerializeField] float height = 0.08f;
    [Tooltip("Degrees from side to side.")]
    [SerializeField] float tilt = 1.5f;
    [Tooltip("Seconds for one full up and down.")]
    [SerializeField] float duration = 3;

    void Update()
    {
        float wave = Time.time * 2 * Mathf.PI / duration;

        // The tilt runs a little slower than the bob, so the motion doesn't look mechanical.
        model.localPosition = Vector3.up * (Mathf.Sin(wave) * height);
        model.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(wave * 0.7f) * tilt);
    }
}
