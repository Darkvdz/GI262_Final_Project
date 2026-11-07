using UnityEngine;

public class Battery : ItemBase
{
    [SerializeField] private float energyAmount = 25f;

    public override void Use()
    {
      
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
           Use();
        }
    }


}
