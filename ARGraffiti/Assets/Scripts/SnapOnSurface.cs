using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SnapOnSurface : MonoBehaviour
{
    public string targetTag = "CubeSurface"; // Cube B 的 tag
    public float offset = 0.01f;               // 吸附时的距离偏移

    private bool hasSnapped = false;
    public GameObject checkCube;

    void OnCollisionEnter(Collision collision)
    {
        if (hasSnapped) return;

        if (collision.gameObject.CompareTag(targetTag))
        {
            checkCube.GetComponent<Renderer>().material.color = Color.yellow;
            Transform target = collision.transform;

    // 吸附在目标物体顶部中心
    Vector3 targetTop = target.position + new Vector3(0, target.localScale.y / 2f + transform.localScale.y / 2f, 0);
    transform.position = targetTop;
    transform.rotation = target.rotation;

    // 取消物理控制
            Rigidbody rb = GetComponent<Rigidbody>();
    if (rb != null)
    {
        rb.isKinematic = true;
    }

    // hasSnapped = true;
        }
    }
}
