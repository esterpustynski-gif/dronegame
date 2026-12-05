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
    }
}
