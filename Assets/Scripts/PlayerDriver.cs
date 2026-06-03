using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDriver : MonoBehaviour
{

    public Vector3[] coordinateMap = { };
    public Vector3[] angleMap = { };
    int index = -1;
    bool isMoving = false;
    float progress = 0;
    Vector3 currentPosition;
    public float duration;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        progress += Time.deltaTime;

        if (Mouse.current.leftButton.wasPressedThisFrame && isMoving == false)
        {
            index += 1;
            isMoving = true;
            progress = 0f;
        }

        if (isMoving == true)
        {
            transform.eulerAngles = angleMap[index % 8];
            currentPosition = Vector3.Lerp(coordinateMap[index % 8], coordinateMap[(index + 1)%8], progress / duration);

            transform.position = currentPosition;
        }

        if (progress >= duration)
        {
            isMoving = false;
        }

    }
}
