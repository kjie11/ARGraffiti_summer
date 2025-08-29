using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockBuilderOntable : MonoBehaviour
{
    [Header("References")]
    public GameObject blockPrefab;                   // 你做的方块预制体

    public GameObject blockOntable; //有重力的物体，不可被复制
    public Transform rayOrigin;                      // 控制器的射线起点，比如 RightHandAnchor

    [Header("Settings")]
    public float maxDistance = 10f;                  // 射线最大距离
    public LayerMask placementMask;                  // 只检测能放方块的对象（例如地面或已有方块）
    public bool SnaptoGrid;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // 放置：右手扳机
        if (OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger))
        {

            CopyPrefab();


        }
    }

    void CopyPrefab()
    {
        if (Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, maxDistance, placementMask))
    {
        float blockSize = blockPrefab.transform.localScale.x;

        // 第一步：把被击中点对齐到整数网格（即目标方块的中心）
      
        Vector3 hitCenter=hit.collider.transform.position;

        // 第二步：根据法线方向偏移一个方块大小
            Vector3 offset = hit.normal * blockSize;
        // 第三步：新方块位置 = 对齐中心 + 偏移
        Vector3 placePos = hitCenter + offset;

        Instantiate(blockOntable, placePos, Quaternion.identity);
    }
    }
}
