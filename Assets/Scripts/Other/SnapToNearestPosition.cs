using UnityEngine;

[ExecuteInEditMode]
public class SnapToNearestPosition : MonoBehaviour
{
    private Vector2[] offsetsFromParentCenter = new Vector2[]
    {
        new Vector2(3.25f, 0f),
        new Vector2(-3.25f, 0f),
        new Vector2(0f, 3.25f),
        new Vector2(0f, -3.25f)
    };

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying)
        {
            SnapToClosestPoint();
        }
    }

    public void SnapToClosestPoint()
    {
        Vector3 childWorldCenter = GetWorldCenter(transform);

        Vector3 parentWorldCenter = transform.parent != null
            ? GetWorldCenter(transform.parent)
            : Vector3.zero;

        Vector2 closestWorldTarget = (Vector2)parentWorldCenter + offsetsFromParentCenter[0];
        float minDistance = Vector2.Distance(childWorldCenter, closestWorldTarget);

        foreach (Vector2 offset in offsetsFromParentCenter)
        {
            Vector2 worldTarget = transform.parent != null
                ? (Vector2)parentWorldCenter + (Vector2)transform.parent.TransformVector(offset)
                : offset;

            float distance = Vector2.Distance(childWorldCenter, worldTarget);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestWorldTarget = worldTarget;
            }
        }

        Vector3 childPivotToCenterOffset = childWorldCenter - transform.position;

        transform.position = new Vector3(
            closestWorldTarget.x - childPivotToCenterOffset.x,
            closestWorldTarget.y - childPivotToCenterOffset.y,
            transform.position.z
        );
    }

    private Vector3 GetWorldCenter(Transform target)
    {
        if (target.TryGetComponent<SpriteRenderer>(out var spriteRenderer))
        {
            return spriteRenderer.bounds.center;
        }
        if (target.TryGetComponent<Collider2D>(out var col2D))
        {
            return col2D.bounds.center;
        }
        if (target.TryGetComponent<RectTransform>(out var rectTransform))
        {
            return rectTransform.TransformPoint(rectTransform.rect.center);
        }

        return target.position;
    }
}