
using UnityEngine;

public class RopeScript : MonoBehaviour
{
    public Rigidbody[] points;
    public float Spring=200f;
    public float len=0.3f;
    private LineRenderer[] line;
    public Rigidbody drone;
    public float maxF=1500f;
    public float currentF=0f;
    public bool broken=false;
    private bool[] ropebreak;
    void Start()
    {
        
        ropebreak=new bool[points.Length-1];
        line=new LineRenderer[points.Length-1];
        LineRenderer og=GetComponent<LineRenderer>();
        for(int i=0;i<points.Length-1;i++)
        {
            GameObject link=new GameObject("Point"+i);
            link.transform.SetParent(transform);
            line[i]=link.AddComponent<LineRenderer>();
            line[i].positionCount=2;
            line[i].useWorldSpace=true;
            line[i].material=og.sharedMaterial;
            line[i].startWidth=og.startWidth;
            line[i].endWidth=og.endWidth;
            line[i].startColor=og.startColor;
            line[i].endColor=og.endColor;
        }
        og.enabled=false;
    }

    void FixedUpdate()
    {
        currentF=0f;
        for(int i=0;i<points.Length-1;i++)
        {
            if(ropebreak[i])
            {
                continue;
            }
            Rigidbody a=points[i];
            Rigidbody b=points[i+1];
            Vector3 diff=b.position-a.position;
            float dist=diff.magnitude;
            if(dist<0.001f)
            {
                continue;
            }
            Vector3 direction=diff.normalized;
            float stretch=dist-len;
            Vector3 force=Spring*stretch*direction;
            float fmag=force.magnitude;
            currentF=Mathf.Max(currentF,fmag);
            if(fmag>maxF)
            {
                ropebreak[i]=true;
                broken=true;
                Debug.Log("Rope broke at link"+i);
                continue;
            }
            if(i!=0)
            {
                a.AddForce(force);
            }
            else
            {
                drone.AddForce(force);
            }
            b.AddForce(-force);
        }
    }
    void LateUpdate()
    {
        for(int i=0;i<points.Length-1;i++)
        {
            if(ropebreak[i])
            {
                line[i].enabled=false;
                continue;
            }
            line[i].SetPosition(0,points[i].position);
            line[i].SetPosition(1,points[i+1].position);
        }
    }
    [ContextMenu("Measure Rope")]
    void MeasureRope()
    {
        float top=Vector3.Distance(points[0].position,points[1].position);
        float bottom=Vector3.Distance(points[points.Length-2].position,points[points.Length-1].position);
        Debug.Log("Top spring length: "+top.ToString("F5")+" m");
        Debug.Log("Bottom spring length: "+bottom.ToString("F5")+" m");
        Debug.Log("Top extension: "+(top-len).ToString("F5")+" m");
        Debug.Log("Bottom extension: "+(bottom-len).ToString("F5")+" m");
    }
}
