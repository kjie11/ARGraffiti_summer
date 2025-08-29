using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Simple3DLineDrawer : MonoBehaviour
{
    
    public Transform rayOrigin;
    public Material lineMaterial;
    public float radius = 0.01f;
    public float segmentSpacing = 0.02f;

    private Vector3? lastPoint = null;

    // 🔄 所有绘图历史，每次按住 trigger 画的线存为一组
    private List<List<GameObject>> allDrawnSegments = new List<List<GameObject>>();

    // ✅ 当前正在绘制的一组线条
    private List<GameObject> currentSegmentGroup = null;
    public float minRadius = 0.005f;
    public float maxRadius = 0.1f;
    public float radiusAdjustSpeed = 0.05f; // 控制变粗/变细的速度

    void Update()
    {
        // ⏺️ 按下 trigger：开始新组
        if (OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger))
        {
            lastPoint = GetFreeDrawPoint();
            currentSegmentGroup = new List<GameObject>();
        }

        // 🎨 持续绘制
        if (OVRInput.Get(OVRInput.RawButton.RIndexTrigger))
        {
            Vector3 currentPoint = GetFreeDrawPoint();

            if (lastPoint.HasValue && Vector3.Distance(lastPoint.Value, currentPoint) > segmentSpacing)
            {
                GameObject cylinder = CreateCylinderBetween(lastPoint.Value, currentPoint, radius);
                currentSegmentGroup?.Add(cylinder);
                lastPoint = currentPoint;
            }
        }

        // ✅ 松开 trigger：保存当前线条组
        if (OVRInput.GetUp(OVRInput.RawButton.RIndexTrigger))
        {
            if (currentSegmentGroup != null && currentSegmentGroup.Count > 0)
            {
                allDrawnSegments.Add(currentSegmentGroup);
            }

            currentSegmentGroup = null;
            lastPoint = null;
        }

        // 🔙 按下 B 键撤销上一次完整绘制
        if (OVRInput.GetDown(OVRInput.Button.Two))
        {
            UndoLastStroke();
        }

        Vector2 input = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick); // 或 SecondaryThumbstick
        float delta = input.y * radiusAdjustSpeed * Time.deltaTime;

        if (Mathf.Abs(delta) > 0.0001f)
        {
            radius += delta;
            radius = Mathf.Clamp(radius, minRadius, maxRadius);
        }
    }

    Vector3 GetFreeDrawPoint()
    {
        return rayOrigin.position + rayOrigin.forward * 0.1f;
    }

    GameObject CreateCylinderBetween(Vector3 start, Vector3 end, float radius)
    {
        Vector3 offset = end - start;
        Vector3 position = start + offset / 2;

        GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cylinder.transform.position = position;
        cylinder.transform.up = offset.normalized;
        cylinder.transform.localScale = new Vector3(radius, offset.magnitude / 2f, radius);

        if (lineMaterial != null)
        {
            cylinder.GetComponent<Renderer>().material = lineMaterial;
        }

        return cylinder;
    }

    void UndoLastStroke()
    {
        if (allDrawnSegments.Count > 0)
        {
            List<GameObject> lastGroup = allDrawnSegments[allDrawnSegments.Count - 1];
            foreach (GameObject go in lastGroup)
            {
                Destroy(go);
            }

            allDrawnSegments.RemoveAt(allDrawnSegments.Count - 1);
        }
    }
}
