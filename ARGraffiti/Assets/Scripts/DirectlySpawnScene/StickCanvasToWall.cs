using System.Collections;
using System.Collections.Generic;
using Meta.XR.MRUtilityKit;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class StickCanvasToWall : MonoBehaviour
{
    // Start is called before the first frame update
    private Collider lastWallCollider = null;
    private Vector3 hitPoint;
    private Vector3 hitNormal;
    public GameObject previewPrefab; // 用于预览的半透明对象
    private GameObject currentPreview; // 当前的预览实例
     private Vector3 finalPosition;
    private Quaternion finalRotation;
    public GameObject prefab;
     public Transform rayOriginTransform;
    private bool spawnEnable=false;
    public Toggle movetoggle;
    private bool moveisOn;


    void Start()
    {
            
        currentPreview = Instantiate(previewPrefab);
        currentPreview.SetActive(false);
    }
    void Update()
    {
        moveisOn = movetoggle.isOn;
        // if (OVRInput.GetDown(OVRInput.Button.One))
        // {
        //     spawnEnable = true;
           

        // }
        // if (OVRInput.GetDown(OVRInput.Button.Two))
        // {
        //     spawnEnable = false;
        // }
        if (spawnEnable == true)
        {
            spawnArea();
        }
    }
    public void spawnArea()
    {
        Ray ray = new Ray(
        rayOriginTransform.position,
        rayOriginTransform.forward
    );

    Vector3? targetPosition = null;
        Quaternion targetRotation = Quaternion.identity; // ✅ 声明变量
         if (Physics.Raycast(ray, out RaycastHit hit, 3f, LayerMask.GetMask("VirtualWall")))
    {
        targetPosition = hit.point;
        targetRotation = Quaternion.LookRotation(-hit.normal)* Quaternion.Euler(0f, 180f, 0f);
    }

    if (targetPosition.HasValue)
        {
            currentPreview.transform.position = targetPosition.Value;
            currentPreview.transform.rotation = targetRotation;
            currentPreview.SetActive(true);

            if (OVRInput.GetDown(OVRInput.Button.One) && prefab != null)
            {
                GameObject obj = Instantiate(prefab, targetPosition.Value+ new Vector3(0f, 0f, -0.2f), targetRotation);
                
                 Debug.Log("prefab rotation: " + prefab.transform.rotation.eulerAngles);
                  Debug.Log("NewPrefab after rotation: " + targetRotation);

                
                return;
                // currentPreview.SetActive(false);

            }
        }




        MRUKAnchor sceneAnchor = null;
        var positioningMethod = MRUK.PositioningMethod.DEFAULT;
        LabelFilter labelFilter = new LabelFilter();
        var bestPose = MRUK.Instance?.GetCurrentRoom()?.GetBestPoseFromRaycast(ray, Mathf.Infinity, labelFilter, out sceneAnchor, positioningMethod);
        if (bestPose.HasValue && sceneAnchor != null)
        {
            float distanceToWall = Vector3.Distance(OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch), bestPose.Value.position);
            
            currentPreview.transform.position = bestPose.Value.position;
            currentPreview.transform.rotation = bestPose.Value.rotation;
            currentPreview.SetActive(true);
            if (OVRInput.GetDown(OVRInput.Button.One) && prefab != null)
            {
                finalPosition = bestPose.Value.position;
                finalRotation = bestPose.Value.rotation* Quaternion.Euler(0f, 180f, 0f);
                // Instantiate(prefab, finalPosition, finalRotation);
                GameObject obj = Instantiate(prefab, finalPosition, finalRotation);
                // spawnEnable = false;
              

                currentPreview.SetActive(false);
                
            }
            
        }
    }

    public void setSpawnEnable()
    {
        if (moveisOn)
        {
            spawnEnable = false;
            currentPreview.SetActive(false);
        }
        else
        {
            spawnEnable = true;
            currentPreview.SetActive(true);
        }
        
    }
    
}
