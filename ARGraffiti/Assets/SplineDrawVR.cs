using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;

// using SplineMesh;
using UnityEngine;
using UnityEngine.Splines;

public class SplineDrawVR : MonoBehaviour
{

    public Transform rightHandTransform;        // 设置为 RightHandAnchor
    public SplineContainer splineContainer;     // 场景中已有 SplineContainer 组件
    public float pointSpacing = 0.01f;          // 最小距离，控制线条平滑度
    public Material lineMaterial;               // 用于动态设置 Extrude 材质
    public float lineRadius = 0.015f;           // 控制线的粗细

    private Spline spline;
    private bool isDrawing = false;

    void Start()
    {
        if (splineContainer == null || rightHandTransform == null)
        {
            Debug.LogError("请设置 splineContainer 和 rightHandTransform！");
            enabled = false;
            return;
        }

        spline = splineContainer.Spline;

        if (spline == null)
        {
            spline = new Spline();
            splineContainer.Spline = spline;
        }

        var meshRenderer = GetComponentInChildren<MeshRenderer>();
        if (meshRenderer != null && lineMaterial != null)
        {
            meshRenderer.material = lineMaterial;
        }

    }

    void Update()
    {
        bool triggerPressed = OVRInput.Get(OVRInput.RawButton.RIndexTrigger);

        if (triggerPressed && !isDrawing)
        {
            spline.Clear();
            isDrawing = true;
        }
        else if (!triggerPressed && isDrawing)
        {
            isDrawing = false;
        }

        if (isDrawing)
        {
            Vector3 worldPos = rightHandTransform.position;
            Vector3 localPos = splineContainer.transform.InverseTransformPoint(worldPos);

            if (spline.Count == 0 || Vector3.Distance(spline[spline.Count - 1].Position, localPos) > pointSpacing)
            {
                spline.Add(new BezierKnot(localPos));
                splineContainer.Spline = spline;

                var extrude = GetComponent<SplineExtrude>();
                if (extrude != null)
                {
                    extrude.Rebuild();  // ✅ 强制重建 Mesh
                }
            }
        }
    }



}
