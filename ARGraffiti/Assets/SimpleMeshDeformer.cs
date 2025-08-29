using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleMeshDeformer : MonoBehaviour
{
    public float deformRadius = 0.01f;
    public float deformStrength = 0.05f;

    private Mesh deformingMesh;
    private Vector3[] originalVertices;
    private Vector3[] displacedVertices;

    private float lastColliderUpdateTime = 0f;
    public float colliderUpdateInterval = 0.1f;

    void Start()
    {
        deformingMesh = GetComponent<MeshFilter>().mesh;
        originalVertices = deformingMesh.vertices;
        displacedVertices = new Vector3[originalVertices.Length];
        originalVertices.CopyTo(displacedVertices, 0);
    }

    public void DeformAt(Vector3 point, Vector3 direction)
    {
        // 将世界空间的点击点转为模型局部坐标
        Vector3 localPoint = transform.InverseTransformPoint(point);

        for (int i = 0; i < displacedVertices.Length; i++)
        {
            Vector3 vertex = displacedVertices[i];
            float distance = Vector3.Distance(vertex, localPoint);

            if (distance < deformRadius)
            {
                float effect = Mathf.Exp(-distance * 10); // 衰减
                displacedVertices[i] += direction * deformStrength * effect;
            }
        }

        deformingMesh.vertices = displacedVertices;
        deformingMesh.RecalculateNormals();
        deformingMesh.RecalculateBounds();
    }
     void UpdateMesh()
    {
        deformingMesh.vertices = displacedVertices;
        deformingMesh.RecalculateNormals();
        deformingMesh.RecalculateBounds();

        // ✅ 限制刷新频率
        if (Time.time - lastColliderUpdateTime > colliderUpdateInterval)
        {
            MeshCollider collider = GetComponent<MeshCollider>();
            if (collider != null)
            {
                collider.sharedMesh = null;
                collider.sharedMesh = deformingMesh;
            }

            lastColliderUpdateTime = Time.time;
        }
    }
}
