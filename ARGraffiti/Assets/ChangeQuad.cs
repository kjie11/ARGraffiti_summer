using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeQuad : MonoBehaviour
{
    public GameObject quad;
    public GameObject prefab; //要生成的prefab
    public Material newMaterial;
    public GameObject newPrefab;

    public void changeQuad()
    {
        quad.SetActive(true);
        Renderer quadRenderer = quad.GetComponent<Renderer>();
        if (quadRenderer != null)
        {
            quadRenderer.material = newMaterial;
        }
        SprayOnWhiteboard sprayScript = GetComponent<SprayOnWhiteboard>();
        if (sprayScript != null)
        {
            sprayScript.prefab = newPrefab;
            Debug.Log("find!!!");
        }
        else
        {
            Debug.Log("not find");
        }

    }
}
