using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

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
            Destroy(gameObject);
            return;
        }
        inputReader = GetComponent<InputReader>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
