using UnityEngine;

public class SlimeSpawner : MonoBehaviour
{
    [Header("Slime")]
    public GameObject slimePrefab;
    public int numberOfSlimes = 10;

    [Header("Terrain")]
    public Terrain terrain;

    void Start()
    {
        SpawnSlimes();
    }

    void SpawnSlimes()
    {
        TerrainData terrainData = terrain.terrainData;
        Vector3 terrainPos = terrain.transform.position;

        for (int i = 0; i < numberOfSlimes; i++)
        {
            // Pick a random point on the terrain
            float randomX = Random.Range(0f, terrainData.size.x);
            float randomZ = Random.Range(0f, terrainData.size.z);

            Vector3 rayStart = new Vector3(
                terrainPos.x + randomX,
                terrainPos.y + 200f,
                terrainPos.z + randomZ
            );

            // Drop a ray onto the terrain
            if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, 500f))
            {
                Instantiate(slimePrefab, hit.point, Quaternion.identity);
            }
        }
    }
}