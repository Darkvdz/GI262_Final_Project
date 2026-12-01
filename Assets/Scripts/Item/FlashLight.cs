using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Rendering.DebugUI;

public class FlashLight : MonoBehaviour
{
    public static FlashLight Instance { get; private set; }

    [Header("Flashlight Settings")]
    public Light2D spotLight;
    public float batteryAmount = 100f;
    public float currentbattery = 100f;
    [SerializeField] private float drainRate = 2f;
    [SerializeField] private  float batteryRemain;

    private InputReader inputReader;
    private Camera mainCam;
    private bool isOn = true;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
            return;
        }

        inputReader = GetComponent<InputReader>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCam= Camera.main;
        currentbattery = batteryAmount;
        batteryRemain = currentbattery;

        if (spotLight == null)
        {
            spotLight = GetComponentInChildren<Light2D>();
        }

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        RotateFlashlight();
        DrainBattery();
    }

    private void OnEnable()
    {
        if (inputReader != null)
        {
            inputReader.FlashLightEvent += TogglePower;
        }
    }

    private void OnDisable()
    {
        if (inputReader != null)
        {
            inputReader.FlashLightEvent -= TogglePower;
        }
    }

    #region Roatate

    private void RotateFlashlight()
    {
        if (Mouse.current == null || mainCam == null || spotLight == null) return;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = mainCam.ScreenToWorldPoint(mouseScreenPos);

        Vector2 lookDir = mouseWorldPos - spotLight.transform.position;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;

        spotLight.transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }
    #endregion

    #region Battery Management

    public void DrainBattery()
    {
        if (isOn && currentbattery > 0f)
        {
            currentbattery -= drainRate * Time.deltaTime;
            batteryRemain = currentbattery;

            if (currentbattery <= 0f)
            {
                currentbattery = 0f;
                batteryRemain = 0f;
                isOn = false;
                if (spotLight != null) spotLight.enabled = false;
            }
        }

        UIManager.Instance.HUD.FlashlightBatteryUpdate(currentbattery);

    }

    public void TogglePower()
    {
        if (DialogueUI.Instance != null && DialogueUI.Instance.IsDialogueOpen) return;
        if (currentbattery <= 0f) return;

        isOn = !isOn;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayAudio("AudioManager.Instance.PlayAudio");
        }

        if (spotLight != null)
        {
            spotLight.enabled = isOn;
        }
    }

    public void RefillBattery(float amount)
    {
        currentbattery = Mathf.Clamp(currentbattery + amount, 0f, batteryAmount);
        batteryRemain = currentbattery;

        if (currentbattery > 0f && isOn && spotLight != null)
        {
            spotLight.enabled = true;
        }
    }
    #endregion




}
