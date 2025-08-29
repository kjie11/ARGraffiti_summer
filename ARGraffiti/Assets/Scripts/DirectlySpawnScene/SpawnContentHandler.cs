using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnContentHandler : MonoBehaviour
{
    public GameObject newPrefab;      // 要设置的新预制体
    public directlySpawn targetScript;     // 目标对象（上面挂有目标脚本）
    // public GameObject checkCube;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void setPrefab()
    {
        if (targetScript == null || newPrefab == null)
        {

            return;
        }

        targetScript.prefab = newPrefab;
         Debug.Log("NewPrefab rotation: " + newPrefab.transform.rotation.eulerAngles);
        // checkCube.GetComponent<Renderer>().material.color = Color.blue;
    }

    // public void setPrefabUpsideDown()
    // {
    //      if (targetScript == null || newPrefab == null)
    // {
    //     return;
    // }

   

    // // 上下颠倒（绕 X 轴旋转 180°）
    // newPrefab.transform.rotation = Quaternion.Euler(180f, 0f, 0f);

  

    // // 赋值给 targetScript
    // targetScript.prefab = newPrefab;
    // }

}
