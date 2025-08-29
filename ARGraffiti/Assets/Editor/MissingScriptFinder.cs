using System.Collections;
using System.Collections.Generic;
using UnityEditor;

using UnityEngine;

public class MissingScriptFinder : MonoBehaviour
{
    // [MenuItem("Tools/Missing Script")]
    // static void FindMissingScripts()
    // {
    //     int goCount = 0, componentsCount = 0, missingCount = 0;
    //     GameObject[] gos = Resources.FindObjectsOfTypeAll<GameObject>();

    //     foreach (GameObject go in gos)
    //     {
    //         if (go.hideFlags != 0) continue;

    //         goCount++;
    //         Component[] components = go.GetComponents<Component>();

    //         for (int i = 0; i < components.Length; i++)
    //         {
    //             componentsCount++;
    //             if (components[i] == null)
    //             {
    //                 missingCount++;
    //                 Debug.LogWarning($"Missing Script found in: {GetFullPath(go)}", go);

    //             }
    //         }
    //     }

    //     Debug.Log($"finish scanning：{goCount} 个 GameObjects，{componentsCount} components，{missingCount} scripts。");
    // }

    // static string GetFullPath(GameObject go)
    // {
    //     return go.transform.parent == null
    //         ? go.name
    //         : GetFullPath(go.transform.parent.gameObject) + "/" + go.name;
    // }

    [MenuItem("Tools/查找 Missing Script")]
    static void FindMissingScripts()
    {
        int goCount = 0, componentsCount = 0, missingCount = 0;
        GameObject[] gos = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject go in gos)
        {
            // 忽略编辑器资源和非场景对象
            if (EditorUtility.IsPersistent(go)) continue;

            // 忽略隐藏对象（比如 Unity 内部系统物体）
            if ((go.hideFlags & HideFlags.HideInHierarchy) != 0) continue;

            goCount++;
            Component[] components = go.GetComponents<Component>();

            for (int i = 0; i < components.Length; i++)
            {
                componentsCount++;
                if (components[i] == null)
                {
                    missingCount++;
                    Debug.LogWarning($"Missing Script found in: {GetFullPath(go)}", go);
                }
            }
        }

        Debug.Log($"finish scanning: {goCount} 个 GameObjects，{componentsCount} components，{missingCount} 个丢失脚本。");
    }

    static string GetFullPath(GameObject go)
    {
        return go.transform.parent == null
            ? go.name
            : GetFullPath(go.transform.parent.gameObject) + "/" + go.name;
    }
    
}
