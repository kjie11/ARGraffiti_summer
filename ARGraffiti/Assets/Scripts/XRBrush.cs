using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OVR;  

public class XRBrush : MonoBehaviour
{
    public Transform brushTip;  
    public GameObject brushStrokePrefab;  

    private LineRenderer currentLineRenderer;
    private List<Vector3> points = new List<Vector3>();  
    public float minDistance = 0.01f;  

    private bool isDrawing = false; 
    public float grabCooldownTime = 0.1f;  
    private float lastDrawTime = -Mathf.Infinity;  
     public float distanceOffset = 0.1f;

    void Update()
    {
        
        // if (OVRInput.Get(OVRInput.RawButton.RHandTrigger))
        if (OVRInput.Get(OVRInput.RawButton.RIndexTrigger))
        {
            if (!isDrawing)
            {
                StartDrawing();  
            }
            else
            {
                ContinueDrawing();  
            }
        }
        else
        {
            if (isDrawing)
            {
                EndDrawing();  
            }
        }
    }

   
    void StartDrawing()
    {
        isDrawing = true;
        points.Clear();

        Vector3 startPosition = brushTip.position + brushTip.forward * distanceOffset;
        GameObject brushStroke = Instantiate(brushStrokePrefab, startPosition, Quaternion.identity);
        currentLineRenderer = brushStroke.GetComponent<LineRenderer>();
        
        if (currentLineRenderer != null)
        {
           
            currentLineRenderer.positionCount = 1;
            currentLineRenderer.SetPosition(0, startPosition);
            points.Add(startPosition);
        }
    }

    
    void ContinueDrawing()
    {
        if (Time.time >= lastDrawTime + grabCooldownTime)
        {
            Vector3 currentPoint = brushTip.position + brushTip.forward * distanceOffset;
            if (points.Count == 0 || Vector3.Distance(currentPoint, points[points.Count - 1]) >= minDistance)
            {
                
                points.Add(currentPoint);
                currentLineRenderer.positionCount = points.Count;
                currentLineRenderer.SetPosition(points.Count - 1, currentPoint);

                
                lastDrawTime = Time.time;
            }
        }
    }

    
    void EndDrawing()
    {
        isDrawing = false;
        currentLineRenderer = null;  
    }
}
