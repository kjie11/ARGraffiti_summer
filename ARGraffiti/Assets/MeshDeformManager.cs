using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshDeformManager : MonoBehaviour
{
    public Transform rightHandRayOrigin;   // 控制器发射点（手柄上某个Transform）
    public float rayDistance = 10f;
    public float deformDepth = -0.05f;
    public LayerMask deformableLayer;
    public GameObject checkcube;

    void Update()
    {
        // 使用 OVRInput 获取控制器 trigger 状态
        if (OVRInput.Get(OVRInput.RawButton.RIndexTrigger)) // 右手 trigger
        {
            if (Physics.Raycast(rightHandRayOrigin.position, rightHandRayOrigin.forward, out RaycastHit hit, rayDistance, deformableLayer))
            {
                var deformTarget = hit.collider.GetComponent<SimpleMeshDeformer>();
                if (deformTarget)
                {
                    checkcube.GetComponent<Renderer>().material.color = Color.blue;
                    Vector3 inward = hit.normal * deformDepth;
                    Vector3 outward = hit.normal * Mathf.Abs(deformDepth);
                    deformTarget.DeformAt(hit.point, outward);
                }
            }
        }
    }
}
