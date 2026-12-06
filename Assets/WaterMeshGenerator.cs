using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class WaterMeshGenerator : MonoBehaviour
{
    [Header("grid and size settings")]
    public int n = 80;         
    public float width = 50f;  
    public float depth = 50f; 

    [Header("Sine wave")]
    public float amplitude = 0.5f;
    public float wavelength = 5f;
    public float frequency = 2f;

    private MeshFilter meshFilter;
    private Mesh mesh;
    
    // Notice the brackets [] here—these are arrays, not single vectors!
    private Vector3[] baseVertices;
    private Vector3[] modVertices;

    void Start()
    {
        meshFilter = GetComponent<MeshFilter>();
        mesh = new Mesh();
        meshFilter.mesh = mesh;

        CreateWaterMesh();
    }

    void CreateWaterMesh()
    {
        baseVertices = new Vector3[(n + 1) * (n + 1)];
        float dx = width / n; 
        float dz = depth / n; 
        int i = 0;
        
        for (int z = 0; z <= n; z++) 
        {
            for (int x = 0; x <= n; x++) 
            {
                float xPos = (x * dx) - (width / 2f);
                float zPos = (z * dz) - (depth / 2f);
                baseVertices[i] = new Vector3(xPos, 0f, zPos);
                i++;
            }
        }

        modVertices = new Vector3[baseVertices.Length];
        System.Array.Copy(baseVertices, modVertices, baseVertices.Length);

        int[] triangles = new int[n * n * 6];
        int t = 0;

        for (int z = 0; z < n; z++) 
        {
            for (int x = 0; x < n; x++) 
            {
                int a = z * (n + 1) + x;      
                int b = a + 1;                
                int c = a + n + 1;           
                int d = c + 1;             
                int[] two = { a, c, b, b, c, d }; 
                two.CopyTo(triangles, t);
                t += 6;
            }
        }
        mesh.vertices = modVertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals(); 
    }

   void Update()
    {
        if (baseVertices == null) return;

        for (int i = 0; i < baseVertices.Length; i++)
        {
            Vector3 v = baseVertices[i];
            float waveY = amplitude * Mathf.Sin((2f * Mathf.PI / wavelength) * v.x + (frequency * Time.time));
            modVertices[i] = new Vector3(v.x, waveY, v.z);

            if (i == 0 && Time.frameCount % 15 == 0)
                Debug.Log($"t={Time.time:F2}s | y={waveY:F3}");
        }
        mesh.vertices = modVertices;
        mesh.RecalculateBounds();
    }
}
