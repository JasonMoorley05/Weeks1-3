using UnityEngine;

public class Timer : MonoBehaviour
{
    public float duration = 3;
    float progress = 0f;
    public Vector3 newPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        progress += Time.deltaTime;
        //Debug.Log(progress);

        if (progress >= duration)
        {
            progress = 0f;
            newPosition = new Vector3(Random.Range(-9f, 9f), Random.Range(-5, 5), 0);
            transform.position = newPosition;
        }

    }
}