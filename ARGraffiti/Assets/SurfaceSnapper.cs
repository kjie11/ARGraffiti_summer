using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SurfaceSnapper : MonoBehaviour
{
      private float cubeSize = 1f;

    private void Start()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            cubeSize = col.bounds.size.x; // 取运行时自己这个方块的实际宽度
        }
        else
        {
            Debug.LogWarning("当前物体上没有 Collider，无法获取 cube 尺寸");
        }
    }

    // private void OnCollisionEnter(Collision collision)
    // {
    //     Renderer rend = GetComponent<Renderer>();
    // if (rend != null && rend.material != null)
    // {
    //     rend.material.color = Color.yellow;
    // }
    //     if (!collision.gameObject.CompareTag("Block")) return;

    //     ContactPoint contact = collision.contacts[0];

    //     Vector3 hitNormal = contact.normal;
    //     Vector3 targetCenter = collision.transform.position;

    //     Vector3 alignedNormal = GetAxisAlignedNormal(-hitNormal);

    //     Vector3 snapPosition = targetCenter + alignedNormal * cubeSize;

    //     transform.position = snapPosition;
    // }

    private void OnTriggerEnter(Collider other)
{
    if (!other.CompareTag("Block")) return;

    Vector3 hitNormal = (transform.position - other.transform.position).normalized;
    Vector3 alignedNormal = -GetAxisAlignedNormal(hitNormal);
    float cubeSize = GetComponent<Collider>().bounds.size.x;

    Vector3 snapPosition = other.transform.position + alignedNormal*cubeSize*(1/2);
    transform.position = snapPosition;
 Renderer rend = GetComponent<Renderer>();
    if (rend != null && rend.material != null)
    {
        rend.material.color = Color.yellow;
    }
}

    Vector3 GetAxisAlignedNormal(Vector3 normal)
    {
        Vector3 axis = Vector3.zero;
        float x = Mathf.Abs(normal.x);
        float y = Mathf.Abs(normal.y);
        float z = Mathf.Abs(normal.z);

        if (x > y && x > z)
            axis.x = Mathf.Sign(normal.x);
        else if (y > x && y > z)
            axis.y = Mathf.Sign(normal.y);
        else
            axis.z = Mathf.Sign(normal.z);

        return axis;
    }
}
