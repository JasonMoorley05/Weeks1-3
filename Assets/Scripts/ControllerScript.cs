using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class ControllerScript : MonoBehaviour
{
    public float moveSpeed;
    public float turnSpeed;
    Vector3 currentRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector3 currentRotation = transform.eulerAngles;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.upArrowKey.isPressed)
        {
            transform.position += transform.up * moveSpeed * Time.deltaTime;
        }
        if (Keyboard.current.downArrowKey.isPressed)
        {
            transform.position -= transform.up * moveSpeed * Time.deltaTime;
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            currentRotation.z -= turnSpeed * Time.deltaTime;
        }
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            currentRotation.z += turnSpeed * Time.deltaTime;
        }

        transform.eulerAngles = currentRotation;
    }
}
