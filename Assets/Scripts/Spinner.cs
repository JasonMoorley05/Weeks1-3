using UnityEngine;

public class Spinner : MonoBehaviour
{
    public float speed;
    public float zMax;
    public float zMin;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 currentRotation = transform.eulerAngles;
        currentRotation.z += speed * Time.deltaTime;
        transform.eulerAngles = currentRotation;

        if (currentRotation.z > zMax)
        {
            speed *= -1f;
        }

        else if(currentRotation.z < zMin)
        {
            speed *= -1f;
        }
    }
}
