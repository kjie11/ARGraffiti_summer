using System.Collections;
using System.Collections.Generic;
using Meta.XR.MRUtilityKit;
using UnityEngine;
using UnityEngine.UI;

public class directlySpawnSnap : MonoBehaviour
{
    public GameObject prefab; //要生成的图片
    public float maxSpawnDistance = 10.0f;
    public GameObject previewPrefab; // 用于预览的半透明对象
    private GameObject currentPreview; // 当前的预览实例
    private Vector3 finalPosition;
    private Quaternion finalRotation;
    private bool hasSpawned = false;
    private bool spawningEnabled = true;
     private Color? selectedColor = null; //选择block的color
    // Start is called before the first frame update
    void Start()
    {

        //  if (GameManager.Instance.pictureprefab!= null)
        // {
        //     prefab = GameManager.Instance.pictureprefab;
        //     // checkText.text="recevied";
        // }

        currentPreview = Instantiate(previewPrefab);
        currentPreview.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        // SpawnArea();
        if (OVRInput.GetDown(OVRInput.Button.Two))
        {
            spawningEnabled = false;
            currentPreview.SetActive(false); // 隐藏预览
            return;
        }

        if (spawningEnabled)
        {
            SpawnArea();
        }
    }
    //解除之前禁用的无法spawn， 并且打开preview prefab
    public void recoverSpawn()
    {
        spawningEnabled = true;
        currentPreview.SetActive(true);
    }
    public void setPreviewPrefab(GameObject newPreview)
    {
        previewPrefab = newPreview;
        if (currentPreview != null)
        {
            Destroy(currentPreview);
        }

        // 生成新的 preview 实例
        currentPreview = Instantiate(previewPrefab);
        currentPreview.SetActive(spawningEnabled); // 根据当前状态显示或隐藏
    }
    private void SpawnArea()
    {

        Ray ray = new Ray(
        OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch),
        OVRInput.GetLocalControllerRotation(OVRInput.Controller.RTouch) * Vector3.forward
    );

        Vector3? targetPosition = null;
        Quaternion targetRotation = Quaternion.identity; // ✅ 声明变量
         if (Physics.Raycast(ray, out RaycastHit hit, maxSpawnDistance, LayerMask.GetMask("VirtualWall")))
    {
        targetPosition = hit.point;
        targetRotation = Quaternion.LookRotation(-hit.normal)* Quaternion.Euler(180f, 180f, 0f);
    }

    if (targetPosition.HasValue)
        {
            currentPreview.transform.position = targetPosition.Value;
            currentPreview.transform.rotation = targetRotation;
            currentPreview.SetActive(true);

            if (OVRInput.GetDown(OVRInput.Button.One) && prefab != null)
            {
                GameObject obj = Instantiate(prefab, targetPosition.Value, targetRotation);
                 Debug.Log("prefab rotation: " + prefab.transform.rotation.eulerAngles);
                  Debug.Log("NewPrefab after rotation: " + targetRotation);

                if (selectedColor.HasValue)
                {
                    Renderer rend = obj.GetComponent<Renderer>();
                    if (rend != null)
                    {
                        Material newMat = new Material(rend.material);
                        newMat.color = selectedColor.Value;
                        rend.material = newMat;
                    }
                }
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
            // if(hasSpawned){
            //     return;
            // }
            if (distanceToWall <= maxSpawnDistance)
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

                    if (selectedColor.HasValue)
                    {
                        Renderer rend = obj.GetComponent<Renderer>();
                        if (rend != null)
                        {
                            Material newMat = new Material(rend.material); // 创建新材质副本
                            newMat.color = selectedColor.Value;
                            rend.material = newMat;
                        }
                    }

                    currentPreview.SetActive(false);
                    // hasSpawned=true;
                }
            }
        }
        // else
        // {
        //     if (Physics.Raycast(ray, out RaycastHit hit, maxSpawnDistance, LayerMask.GetMask("VirtualWall")))
        //     {
                
        //             targetPosition = hit.point;
        //             targetRotation = Quaternion.LookRotation(-hit.normal); // ✅ 正常使用
                
        //     }
        // }
    
    // if (targetPosition.HasValue)
    //     {
    //         currentPreview.transform.position = targetPosition.Value;
    //         currentPreview.transform.rotation = targetRotation;
    //         currentPreview.SetActive(true);

    //         if (OVRInput.GetDown(OVRInput.Button.One) && prefab != null)
    //         {
    //             GameObject obj = Instantiate(prefab, targetPosition.Value, targetRotation);

    //             if (selectedColor.HasValue)
    //             {
    //                 Renderer rend = obj.GetComponent<Renderer>();
    //                 if (rend != null)
    //                 {
    //                     Material newMat = new Material(rend.material);
    //                     newMat.color = selectedColor.Value;
    //                     rend.material = newMat;
    //                 }
    //             }

    //             currentPreview.SetActive(false);
    //         }
    //     }

        




    }
    
    public void changeBlockColor(Image sourceImage)
    {
        if (sourceImage != null)
        {
            selectedColor = sourceImage.material.color;
        }
        else
        {
            selectedColor = Color.yellow;
        }
    }
    public void ChangeBlockColorFromMesh(MeshRenderer meshRenderer)
{
    if (meshRenderer != null && meshRenderer.material != null)
    {
        selectedColor = meshRenderer.material.color;
    }
    else
    {
        selectedColor = Color.blue; // 默认颜色
    }
}
        
}
