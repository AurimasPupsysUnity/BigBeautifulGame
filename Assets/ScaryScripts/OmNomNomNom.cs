using UnityEngine;

public class OmNomNomNom : MonoBehaviour
{
    [Header("Settings")]
    public float amplitude = 1.0f; // How far up and down it goes
    public float frequency = 1.0f; // How fast it moves
    public float offset = 90;

    private Vector3 startPosition;

    void Start()
    {
        // Record the starting position so we oscillate around it
        startPosition = transform.position;
    }

    void Update()
    {
        // Calculate the new Y position using a Sine wave
        float newY = startPosition.y + Mathf.Sin(offset + (Time.time * frequency)) * amplitude;

        // Apply the position
        transform.position = new Vector3(startPosition.x, newY, startPosition.z);
    }
}
