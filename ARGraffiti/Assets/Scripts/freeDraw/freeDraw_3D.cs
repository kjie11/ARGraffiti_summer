using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class freeDraw_3D : MonoBehaviour
{
     public Transform rayStartPoint;          // 控制器上发射射线的位置
    public Color penColor = Color.white;       // 线条颜色
    public float lineWidth = 0.01f;          // 线条宽度
    public string targetTag = "WhiteBoard";  // 需要绘制的目标物体的Tag（可自定义）

    private LineRenderer currentLine;
    private bool isDrawing = false;
    private int linePointCount = 0;
    private List<GameObject> drawnLines = new List<GameObject>(); // ✅ 用于撤回的线条记录
    //  public TextMeshProUGUI debugText;
     private Transform currentHitBoard;
     public Slider widthSlider;

      private Renderer renderer;
    private Material mat;
    private Color originalColor;

    public Toggle toggle;
    private bool isOn;

    public Transform whiteBoard;      // 拖入你的白板 Transform
    public float scaleSpeed = 0.5f;   // 缩放速度
    public float minScale = 0.1f;     // 最小缩放
    public float maxScale = 3f;       // 最大缩放

    public GameObject ColorCube; //和左下角checkcube的颜色一样
    


    void Start()
    {
        
        renderer = GetComponent<Renderer>();
        mat = renderer.material;
        originalColor = mat.color; 
    }


    void Update()
    {
        penColor=ColorCube.GetComponent<Renderer>().material.color;
        isOn = toggle.isOn;
        Ray ray = new Ray(rayStartPoint.position, rayStartPoint.forward);

        // 按下 Trigger 开始新线
        if (OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger))
        {
            if (Physics.Raycast(ray, out RaycastHit hit) && hit.transform.CompareTag(targetTag))
            {
                currentHitBoard=hit.transform;
                StartNewLine(hit.point);
                AddPointToLine(hit.point);
                isDrawing = true;
            }
        }
        // 持续按住 Trigger 继续添加点
        else if (OVRInput.Get(OVRInput.RawButton.RIndexTrigger) && isDrawing)
        {
            if (Physics.Raycast(ray, out RaycastHit hit) && hit.transform.CompareTag(targetTag))
            {
                AddPointToLine(hit.point);
            }
        }
        // 松开 Trigger 停止画线
        else if (OVRInput.GetUp(OVRInput.RawButton.RIndexTrigger))
        {
            isDrawing = false;
            currentLine = null;
        }
        if (OVRInput.GetDown(OVRInput.Button.Two))
        {
            // debugText.text="pressed";
            UndoLastLine();
        }


         Vector2 input = OVRInput.Get(OVRInput.RawAxis2D.RThumbstick); 
        float scaleDelta = input.y * scaleSpeed * Time.deltaTime;

        if (Mathf.Abs(scaleDelta) > 0.001f)
        {
            // Vector3 newScale = whiteBoard.localScale + Vector3.one * scaleDelta;
            Vector3 newScale = whiteBoard.localScale + new Vector3(scaleDelta, scaleDelta, 0f);
            newScale.z = 0.01f;

            newScale = ClampVector3(newScale, minScale, maxScale);
            // whiteBoard.localScale = newScale;
            whiteBoard.GetComponent<PreserveScaleDuringGrab>().SetScale(newScale);
        }
    }

    void StartNewLine(Vector3 startPos)
    {
        GameObject lineObj = new GameObject("DrawnLine");
        if(currentHitBoard!=null){
            lineObj.transform.SetParent(currentHitBoard,true);
        }
        
        currentLine = lineObj.AddComponent<LineRenderer>();

        // 基本样式设置
        currentLine.positionCount = 0;
        currentLine.material = new Material(Shader.Find("Sprites/Default"));
        currentLine.startColor = penColor;
        currentLine.endColor = penColor;
        currentLine.startWidth = lineWidth;
        currentLine.endWidth = lineWidth;
        currentLine.useWorldSpace = false;

        linePointCount = 0;
        drawnLines.Add(lineObj);
    }

    void AddPointToLine(Vector3 point)
    {
        if (currentLine == null) return;

        Vector3 localPoint=currentLine.transform.InverseTransformPoint(point);

        currentLine.positionCount = ++linePointCount;
        currentLine.SetPosition(linePointCount - 1, localPoint);
    }
     void UndoLastLine()
    {
        if (drawnLines.Count == 0) return;

        GameObject lastLine = drawnLines[drawnLines.Count - 1];
        drawnLines.RemoveAt(drawnLines.Count - 1);
        Destroy(lastLine);
    }
    public void OnLineWidthChanged()
{
    if (widthSlider == null) return;

    lineWidth = widthSlider.value;

    
}

    public void ColorRed(){
        penColor = Color.red;   
    }
    public void ColorYellow(){
        penColor = Color.yellow;   
    }
    public void ColorGreen(){
        penColor = Color.green;   
    }
    public void ColorBlue(){
        penColor = Color.blue;   
    }
    public void ColorBlack(){
        penColor=Color.black;

    }
    public void HideWhiteBoard(){
        if(isOn){
            Renderer renderer = GetComponent<Renderer>();
        Material mat = renderer.material;
        Color color = mat.color;
        color.a = 0;  // 0 = 完全透明, 1 = 不透明
        mat.color = color;
        }
        else {
            mat.color = originalColor;
        }
       
    }

Vector3 ClampVector3(Vector3 value, float min, float max)
    {
        return new Vector3(
            Mathf.Clamp(value.x, min, max),
            Mathf.Clamp(value.y, min, max),
            Mathf.Clamp(value.z, min, max)
        );
    }
   
}
