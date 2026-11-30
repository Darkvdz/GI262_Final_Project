using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    public Vector3 offset;

    public static CameraFollow instance;

    [Header("Camera Bounds")]
    public float minX;
    public float maxX;
    public float minY;
    public float maxY;

    private float shakeTimer = 0f;
    private float shakeMagnitude = 0f;

    private void Awake()
    {
        instance = this;
    }

    public void Shake(float duration, float magnitude)
    {
        shakeTimer = duration;
        shakeMagnitude = magnitude;
    }

    private void LateUpdate()
    {
        if (player != null)
        {
            float targetX = player.transform.position.x + offset.x;
            float targetY = player.transform.position.y + offset.y;

            float currentMinX = minX;
            float currentMaxX = maxX;
            float currentMinY = minY;
            float currentMaxY = maxY;

            if (currentMinX > currentMaxX)
            {
                float centerX = (minX + maxX) / 2f;
                currentMinX = centerX;
                currentMaxX = centerX;
            }
            if (currentMinY > currentMaxY)
            {
                float centerY = (minY + maxY) / 2f;
                currentMinY = centerY;
                currentMaxY = centerY;
            }

            float clampedX = Mathf.Clamp(targetX, currentMinX, currentMaxX);
            float clampedY = Mathf.Clamp(targetY, currentMinY, currentMaxY);

            Vector2 shakeOffset = Vector2.zero;
            if (shakeTimer > 0f)
            {
                shakeTimer -= Time.deltaTime;
                shakeOffset = Random.insideUnitCircle * shakeMagnitude;
            }

            transform.position = new Vector3(clampedX + shakeOffset.x, clampedY + shakeOffset.y, transform.position.z);
        }
    }
}