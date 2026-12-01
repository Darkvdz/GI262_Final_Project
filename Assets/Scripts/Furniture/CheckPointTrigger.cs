using UnityEngine;

public class CheckPointTrigger : MonoBehaviour
{
    [Header("Check Point Settings")]
    [SerializeField] private Transform checkPoint;
    [SerializeField] private bool triggerOnce = true;

    private bool hasTriggered = false;

    int i = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (i == 0)
        {
            i++;
            AudioManager.Instance.PlayAudio("SpawnPoint");
        }

        print("trigger");

        if (triggerOnce && hasTriggered) return;

        if (other.CompareTag("Player") || other.GetComponentInParent<Player>() != null)
        {
            hasTriggered = true;

            Transform savePos = (checkPoint != null) ? checkPoint : transform;
            if (GameManager.Instance != null)
            {
                print("saved");
                GameManager.Instance.SaveCheckPoint(savePos);
            }
            else
            {
                print("dont save");
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (TryGetComponent<BoxCollider2D>(out var box))
        {
            Gizmos.color = new Color(0f, 0.7f, 1f, 0.25f);
            Vector3 center = transform.TransformPoint(box.offset);
            Vector3 size = Vector3.Scale(box.size, transform.lossyScale);
            Gizmos.DrawCube(center, size);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(center, size);
        }
    }
}