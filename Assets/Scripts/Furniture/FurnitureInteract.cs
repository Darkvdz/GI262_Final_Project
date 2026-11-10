using UnityEngine;

public class FurnitureInteract : MonoBehaviour
{
    public FurnitureObject furnitureReff;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            furnitureReff.CallOnInteract(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            furnitureReff.CallOnInteract(false);
        }
    }
}
