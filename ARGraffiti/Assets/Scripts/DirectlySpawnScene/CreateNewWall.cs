using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CreateNewWall : MonoBehaviour
{
    public GameObject WallPrefab;
    public Transform trans;

    private GameObject currentWall; // 存储当前生成的墙实例
    public float scaleSpeed = 0.5f; // 缩放速度
    public Vector3 minScale = new Vector3(0.1f, 0.1f, 0.1f); // 最小缩放限制
    public Vector3 maxScale = new Vector3(10f, 10f, 10f);    // 最大缩放限制
    // public Slider widthSlider;
    // public Slider heightSlider;

    // private float xValue=1f;
    // private float yValue=1f;

    // public GameObject checkCube;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // xValue = widthSlider.value;
        // yValue = heightSlider.value;
        if (currentWall != null)
        {
            Vector2 input = OVRInput.Get(OVRInput.RawAxis2D.RThumbstick); // 右手摇杆
        // float scaleDelta = input.y * scaleSpeed * Time.deltaTime;
            // if (input != Vector2.zero)
            // {
            Vector3 newScale = currentWall.transform.localScale;

            newScale.x += input.x * scaleSpeed * Time.deltaTime;
            newScale.y += input.y * scaleSpeed * Time.deltaTime;

            // 限制在最小/最大范围内
            // newScale = Vector3.Max(minScale, Vector3.Min(newScale, maxScale));

            // currentWall.transform.localScale = newScale;
            currentWall.GetComponent<PreserveScaleDuringGrab>().SetScale(newScale);
            // if (scalePreserver != null)
            // {

            // }
            // }
        }
        // checkCube.GetComponent<Renderer>().material.color = Color.yellow;
    }



    public void NewWall()
    {
        currentWall = Instantiate(WallPrefab, trans.position, trans.rotation);
        // currentWall = Instantiate(WallPrefab, trans.position, trans.rotation * Quaternion.Euler(180f, 180f, 0f));
    }
    // public void adjustX()
    // {
    //     Vector3 scale = transform.localScale;
    //     scale.x = xValue;
    // }
    // public void adjustY()
    // {
    //     Vector3 scale = transform.localScale;
    //      scale.y = yValue;
    // }
}
