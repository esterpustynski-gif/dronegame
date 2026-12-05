
using UnityEngine;

public class BoxSpawnerScript : MonoBehaviour
{
    public GameObject[] boxes;
    public int num=10;
    public float w=50f;
    public float l=50f;
    void Start()
    {
        for(int i=0;i<num;i++)
        {
            float x=Random.Range(-w/2f,w/2f);
            float z=Random.Range(-l/2f,l/2f);
            Vector3 pos=transform.position+ new Vector3(x,0.5f,z);
            GameObject box=boxes[i%boxes.Length];
            Instantiate(box,pos,Quaternion.identity);
        }
    }
}
