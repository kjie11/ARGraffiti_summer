using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VRBlockBuilder : MonoBehaviour
{
    [Header("References")]
    public GameObject blockPrefab;                   // 你做的方块预制体
    public Transform rayOrigin;                      // 控制器的射线起点，比如 RightHandAnchor

    [Header("Settings")]
    public float maxDistance = 10f;                  // 射线最大距离
    public LayerMask placementMask;                  // 只检测能放方块的对象（例如地面或已有方块）
    public bool SnaptoGrid;
    
    // public Material newMaterial;

    void Update()
    {
        // 放置：右手扳机
        if (OVRInput.GetDown(OVRInput.RawButton.A))
        {
            if (SnaptoGrid)
            {
                TryPlaceBlockGrid();
            }
            else
            {
                TryPlaceBlock();
            }

        }

        // 删除：右手握把键
        if (OVRInput.GetDown(OVRInput.RawButton.B))
        {
            TryRemoveBlock();
        }

       
    }

    void TryPlaceBlock()
    {
        if (Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, maxDistance, placementMask))
        {

            float blockSize = blockPrefab.transform.localScale.x; // 假设是立方体

            Vector3 placePos = hit.point + hit.normal * blockSize / 2;


            Instantiate(blockPrefab, placePos, Quaternion.identity);
        }
    }
    void TryPlaceBlockGrid()
    {
        if (Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, maxDistance, placementMask))
        {
            float blockSize = blockPrefab.transform.localScale.x;

            // 第一步：把被击中点对齐到整数网格（即目标方块的中心）

            Vector3 hitCenter = hit.collider.transform.position;

            // 第二步：根据法线方向偏移一个方块大小
            Vector3 offset = hit.normal * blockSize;
            // 第三步：新方块位置 = 对齐中心 + 偏移
            Vector3 placePos = hitCenter + offset;

            Instantiate(blockPrefab, placePos, Quaternion.identity);
        }
    }

    void TryRemoveBlock()
    {
        if (Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, maxDistance))
        {
            if (hit.collider != null && hit.collider.CompareTag("Block"))
            {
                Destroy(hit.collider.gameObject);
            }
        }
    }

    Vector3 AlignToGrid(Vector3 position)
    {
        return new Vector3(
            Mathf.Round(position.x),
            Mathf.Round(position.y),
            Mathf.Round(position.z)
        );
    }

    public void changeGridValue(Toggle toggle)
    {
        
        if(toggle.isOn){
           SnaptoGrid = true;
        }
        else {
            SnaptoGrid = false;
        }
    }
    
    // public void changeColor()
    // {



    //     blockPrefab.GetComponent<Renderer>().material = newMaterial;

    // }
}
