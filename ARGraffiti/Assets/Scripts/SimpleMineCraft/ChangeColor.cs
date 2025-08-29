using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColor : MonoBehaviour
{
//    public Color prefabColor;
    public GameObject prefab; //block prefab
    public GameObject spherePrefab;
    public Material newMaterial;

    // public GameObject checkCube;
    public void changeColor()
    {
        // if (prefab != null)
        // {
        //     Renderer renderer = prefab.GetComponent<Renderer>();
        //     // if (renderer != null)
        //     // {
        //     Material newMat = new Material(renderer.material); // 避免修改共享材质
        //     newMat.color = prefabColor;
        //     renderer.material = newMat;

        // prefab.GetComponent<Renderer>().material.color = prefabColor;
        prefab.GetComponent<Renderer>().material = newMaterial;
        spherePrefab.GetComponent<Renderer>().material = newMaterial;
        // checkCube.GetComponent<Renderer>().material = newMaterial;
        // }
        // }
    }
}
