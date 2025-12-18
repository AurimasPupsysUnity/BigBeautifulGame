using UnityEngine;

public class CubeRotator : MonoBehaviour
{
    public Vector3 RotateAmount;

    // Update is called once per frame
    void Update()
    {
        Debug.Log(RotateAmount * Time.deltaTime);
        transform.Rotate(RotateAmount * Time.deltaTime);
    }
}