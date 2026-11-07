using UnityEngine;

[RequireComponent(typeof(InputReader))]
[RequireComponent(typeof(FlashLight))]
public class Player : MonoBehaviour
{
    public InputReader input { get; private set; }
    public FlashLight flashLight { get; private set; };

    private void Awake()
    {
        input = GetComponent<InputReader>();
        flashLight = GetComponent<FlashLight>();
    }
}
