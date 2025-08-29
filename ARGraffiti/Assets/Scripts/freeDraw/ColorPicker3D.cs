using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class ColorPicker3D : MonoBehaviour
{
    public Transform rayOrigin;               // 射线起点（控制器）
    public GameObject checkCube;              // 显示颜色的 Cube

    private Renderer paletteRenderer;         // 调色盘的 Renderer
    private Texture2D colorTexture;           // 自动从材质中获取的贴图

    public TextMeshProUGUI debugText;

    void Start()
    {
        paletteRenderer = GetComponent<Renderer>();

        // 自动获取材质中的 Texture2D
        Texture mainTex = paletteRenderer.material.mainTexture;
        colorTexture = mainTex as Texture2D;

        if (colorTexture == null)
        {
            Debug.LogError("❌ 材质贴图不是 Texture2D，或贴图未开启可读！");
        }
    }

    void Update()
    {
        if (OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger))
        {

            Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                debugText.text = "Hit: " + hit.transform.tag;
                if (hit.transform.CompareTag("ColorPalette"))  // 射线命中当前调色板对象
                {
                    Vector2 uv = hit.textureCoord;

                    int x = Mathf.FloorToInt(uv.x * colorTexture.width);
                    int y = Mathf.FloorToInt(uv.y * colorTexture.height);

                    debugText.text = $"{x}";
                    Color pickedColor = colorTexture.GetPixel(x, y);
                    // debugText.text= $"Picked Color: {pickedColor}";

                    // 改变 checkCube 的颜色
                    if (checkCube != null)
                    {
                        checkCube.GetComponent<Renderer>().material.color = pickedColor;
                    }

                }
            }
        }
    }

    
}
