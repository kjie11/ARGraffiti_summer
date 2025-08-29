using System.Collections;
using System.Collections.Generic;
using Meta.XR.ImmersiveDebugger.UserInterface.Generic;
using UnityEngine;
using UnityEngine.UI;
public class hide : MonoBehaviour
{

    public UnityEngine.UI.Toggle toggle;
    // Start is called before the first frame update
    void Start()
    {
        toggle.onValueChanged.AddListener(checkValue);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void checkValue(bool isOn){
        if(isOn){
            ShowAllChildren();
        }
        else{
            SetAllChildrenTransparent();
        }
    }

    public void SetAllChildrenTransparent()
    {
        foreach (Transform child in transform.GetComponentsInChildren<Transform>())
        {
            // 跳过根对象
            if (child == transform)
                continue;

            MeshRenderer meshRenderer = child.GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                // 确保材质支持透明度
                foreach (Material mat in meshRenderer.materials)
                {
                    Color color = mat.color;
                    color.a = 0.0f; // 设置为半透明
                    mat.color = color;
                    mat.SetFloat("_Mode", 3); // 3表示透明模式，适用于大多数标准着色器
                    mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                    mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    mat.SetInt("_ZWrite", 0);
                    mat.DisableKeyword("_ALPHATEST_ON");
                    mat.EnableKeyword("_ALPHABLEND_ON");
                    mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                    mat.renderQueue = 3000;
                }
            }
        }
    }

    public void ShowAllChildren()
    {
        foreach (Transform child in transform.GetComponentsInChildren<Transform>())
        {
            // 跳过根对象
            if (child == transform)
                continue;

            MeshRenderer meshRenderer = child.GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                // 确保材质支持透明度
                foreach (Material mat in meshRenderer.materials)
            {
                Color color = mat.color;
                color.a = 1.0f; // 设置为半透明
                mat.color = color;
            }
            }
        }
    }
}
