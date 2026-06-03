using UnityEngine;

public class OtherDrivers : MonoBehaviour
{

    public Vector3[] coordinateMap = { };
    public Vector3[] angleMap = { };
    int index = 0;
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

        transform.eulerAngles = angleMap[index % 8];
        currentPosition = Vector3.Lerp(coordinateMap[index % 8], coordinateMap[(index + 1) % 8], progress / duration);

        transform.position = currentPosition;

        if (progress >= duration)
        {
            progress = 0f;
            index += 1;
        }
    }
}
