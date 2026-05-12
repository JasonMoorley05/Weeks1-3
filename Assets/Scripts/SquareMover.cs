using System;
using UnityEngine;

public class SquareMover : MonoBehaviour
{
    Vector3 newPosition;

    public float speed;
    public float xMax = 8.34f;
    public float xMin = -8.34f;
    public float acceleration = 1.001f;
    public float MaxSpeed = 0.1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = 0.001f;
    }

    // Update is called once per frame
    void Update()
    {

        if (Mathf.Abs(speed) < MaxSpeed)
        {
            speed = speed * acceleration;
        }

        if ((transform.position.x > xMax) || (transform.position.x < xMin))
        {
            speed *= -1f;
        }


        newPosition.x += speed * Time.deltaTime;

        transform.position = newPosition;

    }
}

