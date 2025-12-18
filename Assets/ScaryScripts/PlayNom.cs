using System.Collections;
using UnityEngine;

public class PlayNom : MonoBehaviour
{
    public AudioSource audioSource;
    public float minSeconds = 0f;
    public float maxSeconds = 180f;

    void Start()
    {
        StartCoroutine(PlaySoundRoutine());
    }

    IEnumerator PlaySoundRoutine()
    {
        while (true)
        {
            // Pick a random number between your min and max
            float randomWait = Random.Range(minSeconds, maxSeconds);

            // Wait for that specific amount of time
            yield return new WaitForSeconds(randomWait);

            // Play the sound
            if (audioSource != null)
            {
                audioSource.Play();
            }
        }
    }
}