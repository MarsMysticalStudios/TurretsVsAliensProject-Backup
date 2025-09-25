using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    int next_pos = 0;

    EntityStats entityStats;

    // Noise Controll
    [SerializeField] private float noiseSpeed;
    [SerializeField] private float noiseAmplitude;
    [SerializeField] private float noiseFrequency;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        entityStats = GetComponent<EntityStats>();
        noiseSpeed = Random.Range(0, 100f);
    }

    // Update is called once per frame
    void Update()
    {
        //MoveToTarget();
    }

    void FixedUpdate()
    {
        MoveToTarget();
    }

    void MoveToTarget()
    {
        if (entityStats != null && next_pos < WayPointsManager.instance.wayPoints.Count)
        {
            Vector3 target = WayPointsManager.instance.wayPoints[next_pos].position;

            // Waypoint Direction
            Vector3 direction = (target - transform.position).normalized;

            // Calculate a perpendicular vector to the direction
            Vector3 perpendicular = Vector3.Cross(direction, Vector3.forward).normalized;

            // Apply perlin noise to the perpendicular vector
            float noise = Mathf.PerlinNoise(Time.time * noiseFrequency + noiseSpeed, 0f);
            float offset = (noise - 0.5f) * 2f * noiseAmplitude; // Centra o valor em 0

            // Apply the offset to the perpendicular vector
            Vector3 noisyDirection = direction + perpendicular * offset;

            // Move the enemy towards the target with noise
            transform.position += noisyDirection.normalized * entityStats.baseSpeed * Time.deltaTime;

            // Check if the enemy is close enough to the target
            if (Vector3.Distance(transform.position, target) < 0.2f)
            {
                next_pos++;
            }
        }


    }

}
