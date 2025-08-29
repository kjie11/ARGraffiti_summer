using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OVRStickyGrab : MonoBehaviour
{
    [Tooltip("可吸附目标的 Layer")]
    public LayerMask snapTargetLayer;

    [Tooltip("右手锚点，例如 OVRCameraRig/RightHandAnchor")]
    public Transform rightHandAnchor;

    [Tooltip("手和方块的最大抓取距离")]
    public float grabRange = 0.2f;

    private bool isGrabbed = false;
    private Vector3 lastContactNormal;
    private Transform lastHitCube;
    public GameObject checkcube;
    public TextMeshProUGUI debugText;

    void Update()
    {
        // bool triggerDown = OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger);
        // bool triggerHeld = OVRInput.Get(OVRInput.RawButton.RIndexTrigger);
        // bool triggerUp = OVRInput.GetUp(OVRInput.RawButton.RIndexTrigger);

        // // 检查抓取起始
        // if (triggerDown && IsInGrabRange())
        // {
        //     StartGrab();
        // }

        // // 持续拖动（不需要代码，直接跟随父节点）
        // // 可选添加限制逻辑

        // debugText.text="Down: " + triggerDown + "held"+triggerHeld+ " Up: " + triggerUp+ "isGrabbed"+isGrabbed;
        // // 释放吸附
        // if (isGrabbed && triggerUp)
        // {
        //     EndGrab();
        // }
    }

    void OnCollisionEnter(Collision collision)
    {
        checkcube.GetComponent<Renderer>().material.color = Color.green;
        // if (((1 << collision.gameObject.layer) & snapTargetLayer) != 0)
        // {
        ContactPoint contact = collision.contacts[0];
        lastContactNormal = contact.normal;
        lastHitCube = collision.transform;
        // }

    //     if (collision.gameObject.CompareTag("CubeSurface")) // 或其他你设定的目标 tag
    // {
        lastHitCube = collision.transform;

        // 计算目标顶部中心位置 + 偏移
        Vector3 targetTop = lastHitCube.position + new Vector3(
            0,
            lastHitCube.localScale.y / 2f + transform.localScale.y / 2f + 0.01f,
            0);

        transform.position = targetTop;
        transform.rotation = lastHitCube.rotation;

        // 立即冻结/粘住
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezeAll;
            rb.isKinematic = true;
        }

        isGrabbed = false;
        transform.SetParent(null);
    // }
        
    }

    bool IsInGrabRange()
    {
        return Vector3.Distance(transform.position, rightHandAnchor.position) <= grabRange;
    }

    void StartGrab()
    {
        isGrabbed = true;
        transform.SetParent(rightHandAnchor);

        // 解冻 Rigidbody，允许自由移动
        var rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.constraints = RigidbodyConstraints.None;
        }
    }

    void EndGrab()
    {
        // isGrabbed = false;
        transform.SetParent(null);

        if (lastHitCube != null)
        {
            Vector3 targetPos = lastHitCube.position + lastContactNormal * GetBlockSize();
            transform.position = SnapToGrid(targetPos);
            lastHitCube = null;
        }

        // 冻结放下的刚体，防止物理抖动
        var rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezeAll;
            rb.isKinematic = true;
        }
    }

    Vector3 SnapToGrid(Vector3 pos)
    {
        Vector3 size = transform.localScale;
        return new Vector3(
            Mathf.Round(pos.x / size.x) * size.x,
            Mathf.Round(pos.y / size.y) * size.y,
            Mathf.Round(pos.z / size.z) * size.z
        );
    }

    float GetBlockSize()
    {
        return transform.localScale.x; // 假设为立方体（x=y=z）
    }
}
