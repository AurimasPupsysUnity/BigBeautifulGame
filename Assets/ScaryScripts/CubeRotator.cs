using UnityEngine;

public class CubeRotator : MonoBehaviour
{
    public Vector3 RotateAmount;

    // Update is called once per frame
    void Update()
    {
        Debug.Log("bakon");
        transform.Rotate(RotateAmount * Time.deltaTime);
    }
}