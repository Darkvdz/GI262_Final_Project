using UnityEngine;
using UnityEngine.EventSystems;

public class PuzzlePiece : ItemBase, IPointerClickHandler
{

    private GameObject useToUnlock;

    public override void Use()
    {
        unlockDoor();
    }

    private void unlockDoor() 
    {
        Door reffDoor = useToUnlock.GetComponent<Door>();
        if (reffDoor != null)
        {
            reffDoor.unlockDoor();
            Destroy(this.gameObject);
        }
        else 
        {
            throw new System.NotImplementedException("error Can't found door script on useToUnlock | PuzzlePiece.cs");
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Use();
    }
}
