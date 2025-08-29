using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PreserveScaleDuringGrab : MonoBehaviour
{
    private Vector3 lastKnownScale;

    void Start()
    {
        lastKnownScale = transform.localScale;
    }

    void LateUpdate()
    {
        // 如果 scale 被改回去了（如抓取后），强制改回
        if (transform.localScale != lastKnownScale)
        {
            transform.localScale = lastKnownScale;
        }
    }

    public void SetScale(Vector3 newScale)
    {
        transform.localScale = newScale;
        lastKnownScale = newScale;
    }
}
