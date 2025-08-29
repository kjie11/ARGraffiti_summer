using System.Collections;
using System.Collections.Generic;
using Meta.XR.MRUtilityKit;
using UnityEngine;

public class SnapSpawn : MonoBehaviour
{
    public int totalCount = 7;
    public int currentCount = 0;
    public GameObject prefab;
    public GameObject previewPrefab;
    private GameObject currentPreview;
    private Vector3 finalPosition;
    private Quaternion finalRotation;
    private bool enableSpawn = false;


    void Start()
    {
          currentPreview = Instantiate(previewPrefab);
        currentPreview.SetActive(false);
    }
    void Update()
    {
      


        if (enableSpawn == true)
        {
        spawnTree();
        }
    }

    public void Count()
    {
        currentCount += 1;
        if (currentCount == totalCount)
        {
            enableSpawn = true;
        }
        Debug.Log("total count" + currentCount);
    }
   
   
    private void spawnTree()
    {

        Ray ray = new Ray(
        OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch),
        OVRInput.GetLocalControllerRotation(OVRInput.Controller.RTouch) * Vector3.forward
    );

        MRUKAnchor sceneAnchor = null;
        var positioningMethod = MRUK.PositioningMethod.DEFAULT;
        LabelFilter labelFilter = new LabelFilter();
        var bestPose = MRUK.Instance?.GetCurrentRoom()?.GetBestPoseFromRaycast(ray, Mathf.Infinity, labelFilter, out sceneAnchor, positioningMethod);

        
        if (bestPose.HasValue && sceneAnchor != null)
        {
            float distanceToWall = Vector3.Distance(OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch), bestPose.Value.position);
            
            if (distanceToWall <= 5)
            {
                currentPreview.transform.position = bestPose.Value.position;
                currentPreview.transform.rotation = bestPose.Value.rotation;
                currentPreview.SetActive(true);
                if (OVRInput.GetDown(OVRInput.Button.One) && prefab != null)
                {
                    finalPosition = bestPose.Value.position;
                    finalRotation = bestPose.Value.rotation;
                    // Instantiate(prefab, finalPosition, finalRotation);
                    GameObject obj = Instantiate(prefab, finalPosition, finalRotation);


                    currentPreview.SetActive(false);
                    // hasSpawned=true;
                }
            }
        }

    }
}
