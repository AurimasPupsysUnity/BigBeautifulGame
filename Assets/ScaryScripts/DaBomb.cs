using UnityEngine;
using UnityEngine.Diagnostics;

public class DaBomb : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Utils.ForceCrash(ForcedCrashCategory.FatalError);
        // Debug.LogWarning("Utils.ForceCrash(ForcedCrashCategory.AccessViolation);");
        Utils.ForceCrash(ForcedCrashCategory.AccessViolation);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
