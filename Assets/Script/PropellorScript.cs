
using UnityEngine;

public class PropellorScript : MonoBehaviour
{
    public float rotspeed=1000f;
    void Update()
    {
        transform.Rotate(0f,0f,rotspeed*Time.deltaTime,Space.Self);
    }
}
