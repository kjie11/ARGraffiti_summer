using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Jobs;

public class setWhiteBoardPosition : MonoBehaviour
{
    public Transform right;
    public Transform center;
    public Transform left;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void setRight()
    {
        gameObject.transform.position = right.position;
        gameObject.transform.rotation = right.rotation;
    }

    public void setCenter()
    {
        gameObject.transform.position = center.position;
        gameObject.transform.rotation = center.rotation;
    }

    public void setLeft()
    {
        gameObject.transform.position = left.position;
        gameObject.transform.rotation = left.rotation;
    }
}
