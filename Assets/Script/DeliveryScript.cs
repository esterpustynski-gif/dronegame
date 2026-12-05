
using UnityEngine;

public class DeliveryScript : MonoBehaviour
{
    public int delivered=0;
    public int total=10;
    void OnTriggerStay(Collider collider)
    {
        Rigidbody rb=collider.attachedRigidbody;
        if(rb==null)
        {
            return;
        }
        if(rb.CompareTag("Box") && rb.GetComponent<FixedJoint>()==null)
        {
            collider.gameObject.tag="Delivered";
            rb.linearVelocity=Vector3.zero;
            rb.angularVelocity=Vector3.zero;
            rb.isKinematic=true;
            delivered++;
        }
    }
}
