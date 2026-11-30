using UnityEngine;

public class GhostSpawnTrigger : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject ghostPrefab;
    public Transform spawnPoint;

    private bool hasSpawned = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasSpawned) return;

        if (other.CompareTag("Player") || other.GetComponent<Player>() != null)
        {
            hasSpawned = true;

            Vector3 pos = (spawnPoint != null) ? spawnPoint.position : transform.position;
            Instantiate(ghostPrefab, pos, Quaternion.identity);
        }
    }
}