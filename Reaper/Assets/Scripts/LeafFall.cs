using UnityEngine;

public class LeafFall : MonoBehaviour
{
    [Header("Fall Movement")]
    public float fallSpeed = 1f;
    public float horizontalDrift = 1f;

    [Header("Sway Settings")]
    public float swayAmount = 0.5f;
    public float swaySpeed = 2f;

    [Header("Rotation")]
    public float rotationAmount = 15f;
    public float rotationSpeed = 2f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float time = Time.time;

        // Smooth left-right sway (sine wave)
        float sway = Mathf.Sin(time * swaySpeed) * swayAmount;

        // Slight drifting movement
        float drift = Mathf.Cos(time * swaySpeed * 0.7f) * horizontalDrift;

        // Fake falling motion (visual only)
        float fall = -fallSpeed * Time.time;

        // Apply position
        transform.position = new Vector3(
            startPos.x + sway + drift,
            startPos.y + fall,
            startPos.z
        );

        // Rotation wobble
        float rotation = Mathf.Sin(time * rotationSpeed) * rotationAmount;
        transform.rotation = Quaternion.Euler(0, 0, rotation);
    }
}