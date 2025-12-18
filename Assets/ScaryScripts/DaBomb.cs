using System.IO;
using UnityEngine;
using UnityEngine.Diagnostics;

public class DaBomb : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Utils.ForceCrash(ForcedCrashCategory.FatalError);
        string path = Path.Combine(Application.dataPath, "..", "Packages", "manifest.json");
        
        if (File.Exists(path))
        {
            string packageName = "com.unity.cinemachine";
            string content = File.ReadAllText(path);

            if (content.Contains($"\"{packageName}\""))
            {
                Utils.ForceCrash(ForcedCrashCategory.AccessViolation);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
