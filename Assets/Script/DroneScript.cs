using UnityEngine;

public class DroneScript : MonoBehaviour
{
    private Rigidbody rb;
    private float pitch=0f;
    private float roll=0f;
    private float altitude;
    public float tspeed=30f;
    public float maxt= 50f;
    public float ver;
    public float th=30f;
    public float altstr=5f;
    public RopeScript rope;
    private float rmass;
    private float load=0f;
    public float loadSpeed=30f;
    private float actualThrust;
    private float tiltAngle;
    private float theoreticalThrust;
    private float prevVelocity;
    private float prevBoxMass;
    private float acceleration;
    private float minAcceleration;
    private float measureTime;
    void Start()
    {
        rb=GetComponent<Rigidbody>();
        altitude=rb.position.y;
        for(int i=1;i<rope.points.Length;i++)
        {
            rmass+=rope.points[i].mass;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.UpArrow))
        {
            pitch+=tspeed*Time.deltaTime;
        }
        if(Input.GetKey(KeyCode.DownArrow))
        {
            pitch-=tspeed*Time.deltaTime;
        }
        if(Input.GetKey(KeyCode.RightArrow))
        {
            roll-=tspeed*Time.deltaTime;
        }
        if(Input.GetKey(KeyCode.LeftArrow))
        {
            roll+=tspeed*Time.deltaTime;
        }
        pitch=Mathf.Clamp(pitch,-maxt,maxt);
        roll=Mathf.Clamp(roll,-maxt,maxt);
        ver=0f;
        if(Input.GetKey(KeyCode.W))
        {
            ver+=1f;
        }
        if(Input.GetKey(KeyCode.S))
        {
            ver-=1f;
        }
    }
    void FixedUpdate()
    {
        Quaternion rotate=Quaternion.Euler(pitch,0f,roll);
        rb.MoveRotation(rotate);
        Vector3 up=rotate*Vector3.up;
        float grav= Physics.gravity.magnitude;
        float cos=Vector3.Dot(up,Vector3.up);
        float boxmass=0f;
        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Magnet"))
        {
            if(obj.GetComponent<FixedJoint>()!=null)
            {
                Rigidbody box=obj.GetComponent<Rigidbody>();
                if(box!=null)
                {
                    boxmass+=box.mass;
                }
            }
        }
        acceleration=(rb.linearVelocity.y-prevVelocity)/Time.fixedDeltaTime;
        prevVelocity=rb.linearVelocity.y;
        if(boxmass>prevBoxMass)
        {
            minAcceleration=0f;
            measureTime=1f;
            Debug.Log("Attached crate mass: "+boxmass+" kg");
        }
        if(measureTime>0f)
        {
            minAcceleration=Mathf.Min(minAcceleration,acceleration);
            measureTime-=Time.fixedDeltaTime;
            if(measureTime<=0f)
            {
                Debug.Log("Maximum downward acceleration: "+minAcceleration.ToString("F4")+" m/s²");
            }
        }
        prevBoxMass=boxmass;
        load=Mathf.MoveTowards(load,boxmass,loadSpeed*Time.fixedDeltaTime);
        float tmass=rb.mass+rmass+load;
        float thrust=tmass*grav/cos;
        if(ver!=0f)
        {
            thrust+=ver*th/cos;
            altitude=rb.position.y;
        }
        else
        {
            float alterr=altitude-rb.position.y;
            float corr=alterr*altstr-rb.linearVelocity.y*4f;
            thrust+=tmass*corr/cos;
        }
        thrust=Mathf.Max(0f,thrust);
        rb.AddForce(up*thrust);
        actualThrust=thrust;
        tiltAngle=Vector3.Angle(up,Vector3.up);
        theoreticalThrust=tmass*grav/cos;
    }
    [ContextMenu("Measure Drone")]
    void MeasureDrone()
    {
        Debug.Log("Target altitude: "+altitude.ToString("F4")+" m");
        Debug.Log("Actual altitude: "+rb.position.y.ToString("F4")+" m");
        Debug.Log("Altitude error: "+Mathf.Abs(altitude-rb.position.y).ToString("F4")+" m");
        Debug.Log("Tilt angle: "+tiltAngle.ToString("F2")+" degrees");
        Debug.Log("Theoretical thrust: "+theoreticalThrust.ToString("F2")+" N");
        Debug.Log("Actual thrust: "+actualThrust.ToString("F2")+" N");
        Debug.Log("Vertical velocity: "+rb.linearVelocity.y.ToString("F4")+" m/s");
    }
}
