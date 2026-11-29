using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class ShowLight : MonoBehaviour
{
    public GameObject lightArea;
    public GameObject lightRay;
    public bool canRotate = false;

    private Camera mainCam;
    //private bool isOn = true;

    [SerializeField] private float maxAngleLimit = 45f;
    private float initialAngle;

    private void Awake()
    {
        lightArea.SetActive(false);
        lightRay.SetActive(false);
        mainCam = Camera.main;
    }

    private void Start()
    {
        initialAngle = lightRay.transform.eulerAngles.z;
        if (initialAngle > 180f) initialAngle -= 360f;
    }


    public void Off() 
    {
        lightArea.SetActive(false);
        lightRay.SetActive(false);
    }
    public void On() 
    {
        lightArea.SetActive(true);
        lightRay.SetActive(true);
    }

    #region Roatate

    private void Update()
    {
        if (canRotate)
        {
            RotateFlashlight();
        }
    }

    private void RotateFlashlight()
    {
        if (Mouse.current == null || mainCam == null || lightRay == null) return;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = mainCam.ScreenToWorldPoint(mouseScreenPos);

        Vector2 lookDir = mouseWorldPos - lightRay.transform.position;
        float targetAngle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;

        float deltaAngle = Mathf.DeltaAngle(initialAngle, targetAngle);

        float clampedDelta = Mathf.Clamp(deltaAngle, -maxAngleLimit, maxAngleLimit);

        lightRay.transform.rotation = Quaternion.Euler(0f, 0f, initialAngle + clampedDelta);
    }
    #endregion


}
