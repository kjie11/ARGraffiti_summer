using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class jump : MonoBehaviour
{
    public float bounceAmplitude = 0.05f;  // 跳动幅度
    public float bounceFrequency = 12f;    // 跳动频率

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float newY = startPos.y + Mathf.Sin(Time.time * bounceFrequency) * bounceAmplitude;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }
}
