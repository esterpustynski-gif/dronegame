
using UnityEngine;
public class MagnetScript : MonoBehaviour
{
    public float range=2f;
    public float strength=100f;
    public bool magnet=false;
    void Update()
    {
        if(magnet && Input.GetKeyDown(KeyCode.Space))
        {
            if(CompareTag("Magnet"))
            {
                gameObject.tag="Untagged";
                foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Magnet"))
                {
                    obj.tag="Box";
                    Destroy(obj.GetComponent<FixedJoint>());
                }
            }
            else
            {
                gameObject.tag="Magnet";
            }
        }
    }
    void FixedUpdate()
    {
        if(!CompareTag("Magnet"))
        {
            return;
        }
        Collider[] coll=Physics.OverlapSphere(transform.position,range);
        foreach(Collider obj in coll)
        {
            if(obj.CompareTag("Box") && obj.attachedRigidbody != null)
            {
                Vector3 dir=transform.position-obj.transform.position;
                obj.attachedRigidbody.AddForce(dir.normalized*strength);
            }
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if(!CompareTag("Magnet"))
        {
            return;
        }
        if(collision.gameObject.CompareTag("Box") && collision.rigidbody!=null)
        {
            FixedJoint joint=collision.gameObject.AddComponent<FixedJoint>();
            joint.connectedBody=GetComponent<Rigidbody>();
            collision.gameObject.tag="Magnet";
        }
    }
}
