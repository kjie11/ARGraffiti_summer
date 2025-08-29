using System.Collections;
using System.Collections.Generic;
using Oculus.Interaction;
using UnityEngine;

public class SnapGroupChecker : MonoBehaviour
{
  

    public int totolNumber=3;
    private int count = 0;
    // public GameObject checkCube;
    public GameObject spawn;
    public GameObject spawnModel;

    void Start()
    {

    }

    void Update()
    {
        checkCount();
    }

    void checkCount()
    {
        if (count == totolNumber)
        {
            // checkCube.GetComponent<Renderer>().material.color = Color.yellow;
            spawn.gameObject.SetActive(true);
            spawnModel.gameObject.SetActive(true);
        }
    }
    public void countBlock()
    {
        count+= 1;
    }
}
