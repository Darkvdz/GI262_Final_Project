using UnityEngine;

[ExecuteInEditMode]
public class SnapToNearestPosition : MonoBehaviour
{
    private Vector2[] localTargets = new Vector2[]
    {
        new Vector2(1.25f, 0f),
        new Vector2(-1.25f, 0f),
        new Vector2(0f, 1.25f),
        new Vector2(0f, -1.25f)
    };

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying)
        {
            SnapToClosestLocalPoint();
        }
    }

    public void SnapToClosestLocalPoint()
    {   
        Vector2 currentLocalPos = transform.localPosition;

        Vector2 closestTarget = localTargets[0];
        float minDistance = Vector2.Distance(currentLocalPos, localTargets[0]);

        foreach (Vector2 target in localTargets)
        {
            float distance = Vector2.Distance(currentLocalPos, target);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestTarget = target;
            }
        }

        transform.localPosition = new Vector3(closestTarget.x, closestTarget.y, transform.localPosition.z);
    }
}
