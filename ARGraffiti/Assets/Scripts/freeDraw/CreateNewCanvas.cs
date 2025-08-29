using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateNewCanvas : MonoBehaviour
{
    public GameObject CanvasPrefab;
    public Transform trans;
    private GameObject currentCanvas; // 存储当前生成的墙实例
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NewCanvas()
    {

        currentCanvas = Instantiate(CanvasPrefab, trans.position, trans.rotation);
        // currentCanvas = Instantiate(CanvasPrefab, trans.position, trans.rotation * Quaternion.Euler(180f, 120f, 0f));
    }
}
