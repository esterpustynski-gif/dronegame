using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public Transform drone;
    public float dist = 10f;
    public float sens = 3f;
    private float angle = 0f;
    void LateUpdate()
    {
        if(Input.GetMouseButton(1))
        {
            angle+=Input.GetAxis("Mouse X")*sens;
        }
        Quaternion rotation=Quaternion.Euler(0f, angle, 0f);
        transform.position=drone.position+rotation*new Vector3(0f, 0f, -dist);
        transform.rotation = rotation;
    }
}