using System.Collections.Generic;
using UnityEngine;

public class WhirlScript : MonoBehaviour
{
    private struct Droplet
    {
        public Rigidbody body;
        public float spawnAt;
    }

    [Header("Water drops")]
    public GameObject DropletPrefab;
    public float dropsPerSecond = 35f;
    public float lifetime = 4f;
    public float speed = 4f;
    public float angle = 26f;

    [Header("Push and pull forces")]
    public float airSlowdown = 1f;
    public float pushup = 12f;
    public float spininbottom = 1f;
    public float extraspinperm = 1.5f;
    public float pullcenter = 10f;

    private readonly List<Droplet> activeBalls = new List<Droplet>();
    private float spawnTimer;
    private float waterY;

    void Start()
    {
        waterY = transform.position.y;
    }

    void Update()
    {
        MakeNewBalls();
        CleanUpOldBalls();
    }

    void FixedUpdate()
    {
        Vector3 center = transform.position;
        for (int i = 0; i < activeBalls.Count; i++)
        {
            Rigidbody rb = activeBalls[i].body;
            if (rb == null) continue;

            rb.linearDamping = airSlowdown;

            // How high is the ball above the water?
            float height = Mathf.Max(0f, rb.position.y - waterY);

            // How far is the ball from the middle line?
            float dx = rb.position.x - center.x;
            float dz = rb.position.z - center.z;
            float distance = Mathf.Sqrt(dx * dx + dz * dz);

            // 1. Push straight up
            Vector3 push = Vector3.up * pushup;

            if (distance > 0.0001f)
            {
                // Direction around the circle
                Vector3 spinDir = new Vector3(-dz / distance, 0f, dx / distance);
                // Direction back toward the middle
                Vector3 inwardDir = new Vector3(-dx / distance, 0f, -dz / distance);

                // Spin gets stronger higher up, making the top wider
                float spinStrength = spininbottom + extraspinperm * height;

                push += spinDir * spinStrength;
                push += inwardDir * pullcenter;
            }

            rb.AddForce(push, ForceMode.Force);
        }
    }

    void MakeNewBalls()
    {
        if (DropletPrefab == null) return;

        spawnTimer += dropsPerSecond * Time.deltaTime;
        while (spawnTimer >= 1f)
        {
            spawnTimer -= 1f;

            Vector3 dir = RandomUpCone(angle);
            GameObject ball = Instantiate(DropletPrefab, transform.position, Quaternion.identity);
            Rigidbody rb = ball.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.linearDamping = airSlowdown;
                rb.linearVelocity = dir * speed;
                activeBalls.Add(new Droplet { body = rb, spawnAt = Time.time });
            }
            else
            {
                Destroy(ball, lifetime);
            }
        }
    }

    void CleanUpOldBalls()
    {
        for (int i = activeBalls.Count - 1; i >= 0; i--)
        {
            if (activeBalls[i].body == null)
            {
                activeBalls.RemoveAt(i);
                continue;
            }

            if (Time.time - activeBalls[i].spawnAt >= lifetime)
            {
                Destroy(activeBalls[i].body.gameObject);
                activeBalls.RemoveAt(i);
            }
        }
    }

    Vector3 RandomUpCone(float maxAngleDeg)
    {
        float rad = maxAngleDeg * Mathf.Deg2Rad;
        float cosTheta = Mathf.Lerp(1f, Mathf.Cos(rad), Random.value);
        float sinTheta = Mathf.Sqrt(Mathf.Max(0f, 1f - cosTheta * cosTheta));
        float phi = Random.Range(0f, Mathf.PI * 2f);

        return new Vector3(
            sinTheta * Mathf.Cos(phi),
            cosTheta,
            sinTheta * Mathf.Sin(phi)
        ).normalized;
    }
}

    
