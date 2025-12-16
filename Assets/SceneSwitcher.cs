using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SceneManager.LoadScene("/DetailedScenes/Scene2");
    }

    // Update is called once per frame
    void Update()
    {

    }
}
