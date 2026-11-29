using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class InteractWarning : MonoBehaviour
{
    [SerializeField] private LayerMask targetLayer; 
    private BoxCollider2D boxCol;
    private bool isOverlapping = false;

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying)
        {
            if (boxCol == null) boxCol = GetComponent<BoxCollider2D>();

            Vector2 center = transform.TransformPoint(boxCol.offset);

            Vector2 size = new Vector2(
                boxCol.size.x * Mathf.Abs(transform.lossyScale.x),
                boxCol.size.y * Mathf.Abs(transform.lossyScale.y)
            );

            float angle = transform.eulerAngles.z;

            Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, angle, targetLayer);

            isOverlapping = false;
            foreach (var hit in hits)
            {
                if (hit.gameObject != this.gameObject)
                {
                    isOverlapping = true;
                    break;
                }
            }

            Gizmos.color = isOverlapping ? new Color(1f, 0f, 0f, 0.5f) : new Color(0f, 1f, 0f, 0.3f);

            Gizmos.matrix = Matrix4x4.TRS(center, Quaternion.Euler(0, 0, angle), Vector3.one);
            Gizmos.DrawCube(Vector3.zero, size);
        }
    }
}