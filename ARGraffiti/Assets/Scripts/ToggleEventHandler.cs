using System.Collections;
using System.Collections.Generic;
using UnityEngine;


using UnityEngine.UI;

public class ToggleEventHandler : MonoBehaviour
{
    public Toggle myToggle;  // 这是 Toggle 组件
    public Renderer objectRenderer;  // 控制的物体的 Renderer，用于改变颜色

    void Start()
    {
        // 绑定 Toggle 的点击事件
        myToggle.onValueChanged.AddListener(OnToggleChanged);
    }

    // 当 Toggle 状态变化时触发
    void OnToggleChanged(bool isOn)
    {
        if (isOn)
        {
            // 切换颜色为红色
            objectRenderer.material.color = Color.red;
        }
        else
        {
            // 切换颜色为绿色
            objectRenderer.material.color = Color.green;
        }
    }

    void OnDestroy()
    {
        // 确保移除监听器
        myToggle.onValueChanged.RemoveListener(OnToggleChanged);
    }
}
