using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemCopy : MonoBehaviour
{
    public Color newColor = Color.yellow;   // 按下时要变的颜色
    public Vector3 spawnOffset = new Vector3(0.2f, 0, 0); // 新对象生成的偏移位置
    public GameObject copyPrefab;
    public float maxDistance = 10f;
     public LayerMask targetMask;

    private void Update()
    {
        // 检测是否按下了右手 RTrigger（IndexTrigger）
        // if (OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger))
        // {
        //     ApplyColor();
        //     CopySelf();
        // }

        if (OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger))
        {
            Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Color.green;
        }
        //     if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, maxDistance, targetMask))
        //     {
                

               
        // if (renderer != null)
        // {
        //     renderer.material.color = Color.black;
        // }
                // GameObject target = hit.collider.gameObject;

                // if (target.CompareTag("Copyable"))
                // {

                ApplyColor();
                CopySelf();
                // }
            // }
        }
    }

    void ApplyColor()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = newColor;
        }
    }

    void CopySelf()
    {
        Vector3 spawnPosition = transform.position;
        Instantiate(copyPrefab, spawnPosition, transform.rotation);
    }
}
