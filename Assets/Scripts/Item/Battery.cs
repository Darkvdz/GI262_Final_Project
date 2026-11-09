using UnityEngine;

public class Battery : ItemBase
{
    [SerializeField] private float energyAmount = 25f;

    public override void Use()
    {
        if (FlashLight.Instance != null)
        {
            FlashLight.Instance.RefillBattery(energyAmount);
            Destroy(gameObject);
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Use();
        }
    }

}
