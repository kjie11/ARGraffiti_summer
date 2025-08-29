// using System.Collections;
// using System.Collections.Generic;
// using Oculus.Interaction;
// using UnityEngine;

// public class TubeDrawVR : MonoBehaviour
// {
//     public Transform rightHandTransform;
//     public Material lineMaterial;
//     private List<Vector3> path = new();
//     private Oculus.Interaction.TubeRenderer currentTube;
//     private float minDistance = 0.01f;
//     private TubeRenderer tubeRenderer;
//     void Start()
// {
//     tubeRenderer = GetComponent<TubeRenderer>();
//     if (tubeRenderer == null)
//     {
//         Debug.LogError("TubeRenderer not found on this GameObject!");
//         enabled = false;
//         return;
//     }
// }


//    void Update()
// {
//     if (OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger))
//     {
//         ResetTube();  // ✅ 使用已有 TubeRenderer，而不是新建
//     }

//     if (OVRInput.Get(OVRInput.RawButton.RIndexTrigger) && currentTube != null)
//     {
//         Vector3 currentPos = rightHandTransform.position;
//         if (path.Count == 0 || Vector3.Distance(path[path.Count - 1], currentPos) > minDistance)
//         {
//             path.Add(currentPos);
//             RenderCurrentTube();
//         }
//     }
// }
//     void ResetTube()
//     {
//         var filter = GetComponent<MeshFilter>();
//         if (filter == null)
//         {
//             filter = gameObject.AddComponent<MeshFilter>();
//         }
//         filter.mesh = new Mesh();

//         // var renderer = GetComponent<MeshRenderer>();
//         // if (renderer == null)
//         // {
//         //     renderer = gameObject.AddComponent<MeshRenderer>();
//         // }
//         // renderer.material = lineMaterial;
//         var renderer = GetComponent<MeshRenderer>();
//         if (renderer == null)
//         {
//             renderer = gameObject.AddComponent<MeshRenderer>();
//         }

//         if (lineMaterial != null)
//         {
//             var defaultMat = new Material(Shader.Find("Standard"));
//             defaultMat.color = Color.yellow;
//             renderer.material = defaultMat;
//         }
//         else
//         {
//             // ✅ fallback：保证即使没设置也有亮的默认材质
//             var defaultMat = new Material(Shader.Find("Standard"));
//             defaultMat.color = Color.yellow;
//             renderer.material = defaultMat;
//         }

//         tubeRenderer.InjectAllTubeRenderer(filter, renderer, divisions: 8, bevel: 4);
//         tubeRenderer.Radius = 0.015f;

//         currentTube = tubeRenderer;
//         // path.Clear();
    

//     // ✅ 避免颜色变暗设置
//     Gradient gradient = new Gradient();
//     gradient.SetKeys(
//         new GradientColorKey[] {
//             new GradientColorKey(Color.white, 0f),
//             new GradientColorKey(Color.white, 1f)
//         },
//         new GradientAlphaKey[] {
//             new GradientAlphaKey(1f, 0f),
//             new GradientAlphaKey(1f, 1f)
//         }
//     );

//     currentTube.Gradient = gradient;
//     currentTube.Tint = Color.white;
//     currentTube.ProgressFade = 1f;
//     currentTube.Progress = 1f;
// }
//     void RenderCurrentTube()
//     {
//         List<TubePoint> points = new();
//         float length = 0f;
//         for (int i = 0; i < path.Count; i++)
//         {
//             if (i > 0)
//                 length += Vector3.Distance(path[i], path[i - 1]);

//             points.Add(new TubePoint
//             {
//                 position = path[i],
//                 rotation = Quaternion.identity,
//                 relativeLength = 0f // We'll update below
//             });
//         }

//         // 填充 relativeLength
//         for (int i = 0; i < points.Count; i++)
// {
//     float p = (points.Count > 1) ? i / (float)(points.Count - 1) : 0f;
//     var temp = points[i];
//     temp.relativeLength = Mathf.Clamp01(p);  // 额外加个保险
//     points[i] = temp;
// }
//         currentTube.RenderTube(points.ToArray(), Space.World);
//     }
// }

using System.Collections.Generic;
using Oculus.Interaction;
using UnityEngine;

public class TubeDrawVR : MonoBehaviour
{
    public Transform rightHandTransform;
    public Material lineMaterial;
    public GameObject tubePrefab; // ✅ 拖入含 TubeRenderer 的 prefab

    private List<Vector3> path = new();
    private TubeRenderer currentTube;
    private float minDistance = 0.01f;

    private List<GameObject> drawnTubes = new(); // ✅ 所有线段对象列表

    private Material sharedMaterial;
    private Mesh sharedMesh;
    public MeshFilter templateFilter;
    public MeshRenderer templateRenderer;

    void Start()
    {
        if (tubePrefab != null)
        {
            var temp = tubePrefab.GetComponent<MeshFilter>();
            if (temp != null)
            {
                sharedMesh = temp.sharedMesh;
            }

            var rend = tubePrefab.GetComponent<MeshRenderer>();
            if (rend != null)
            {
                sharedMaterial = rend.sharedMaterial;
            }
        }
    }

    void Update()
    {
        // ✅ 开始绘制新线
        if (OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger))
        {
            CreateNewTube();
        }

        // ✅ 绘制中：添加路径点
        if (OVRInput.Get(OVRInput.RawButton.RIndexTrigger) && currentTube != null)
        {
            Vector3 currentPos = rightHandTransform.position;
            if (path.Count == 0 || Vector3.Distance(path[path.Count - 1], currentPos) > minDistance)
            {
                path.Add(currentPos);
                RenderCurrentTube();
            }
        }

        // ✅ 撤销上一条线
        if (OVRInput.GetDown(OVRInput.RawButton.B))
        {
            UndoLastTube();
        }
    }



    // void CreateNewTube()
    // {
    //     GameObject tubeObj = Instantiate(tubePrefab, transform);

    //     currentTube = tubeObj.GetComponent<TubeRenderer>();
    //     if (currentTube == null)
    //     {
    //         Debug.LogError("TubeRenderer component not found in prefab!");
    //         return;
    //     }

    //     var prefabTube = tubePrefab.GetComponent<TubeRenderer>();
    //     if (prefabTube != null)
    //     {
    //         currentTube.Gradient = prefabTube.Gradient;
    //         currentTube.Tint = prefabTube.Tint;
    //         currentTube.ProgressFade = prefabTube.ProgressFade;
    //         currentTube.Progress = prefabTube.Progress;
    //         currentTube.Radius = prefabTube.Radius;

    //     }


    //     path = new List<Vector3>();       // 清空路径准备新线条
    //     drawnTubes.Add(tubeObj);          // 记录以便后续撤销
    // }
 void CreateNewTube()
    {
        GameObject tubeObj = Instantiate(tubePrefab, transform);
         var filter = tubeObj.GetComponent<MeshFilter>();
    // if (filter != null && templateFilter != null && templateFilter.sharedMesh != null)
    // {
    //     // ✅ 复制 templateFilter 的 mesh 到新实例中
    //     filter.sharedMesh = Instantiate(templateFilter.sharedMesh);
    // }
    //   var renderer = tubeObj.GetComponent<MeshRenderer>();
    // if (renderer != null && templateRenderer != null && templateRenderer.sharedMaterial != null)
    // {
    //     renderer.sharedMaterial = templateRenderer.sharedMaterial;
    // }
        currentTube = tubeObj.GetComponent<TubeRenderer>();

        if (currentTube == null)
        {
            Debug.LogError("TubeRenderer component missing on prefab!");
            return;
        }

        path = new List<Vector3>();
        drawnTubes.Add(tubeObj);
    }
    void RenderCurrentTube()
    {
        List<TubePoint> points = new();
        float length = 0f;

        for (int i = 0; i < path.Count; i++)
        {
            if (i > 0)
                length += Vector3.Distance(path[i], path[i - 1]);

            points.Add(new TubePoint
            {
                position = path[i],
                rotation = Quaternion.identity,
                relativeLength = 0f
            });
        }

        for (int i = 0; i < points.Count; i++)
        {
            float p = (points.Count > 1) ? i / (float)(points.Count - 1) : 0f;
            var temp = points[i];
            temp.relativeLength = Mathf.Clamp01(p);
            points[i] = temp;
        }

        currentTube.RenderTube(points.ToArray(), Space.World);
    }

    void UndoLastTube()
    {
        if (drawnTubes.Count > 0)
        {
            GameObject last = drawnTubes[drawnTubes.Count - 1];
            Destroy(last);
            drawnTubes.RemoveAt(drawnTubes.Count - 1);
        }
    }
}
