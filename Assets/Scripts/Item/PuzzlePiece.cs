using UnityEngine;
using UnityEngine.EventSystems;

public class PuzzlePiece : ItemBase, IPointerClickHandler
{

    public GameObject useToUnlock;

    public override void Use()
    {
        unlockDoor();

        if (GameManager.Instance.currentStorage != null)
        {
            GameManager.Instance.currentStorage.haveKey = false;
        }
        else 
        {
            throw new System.NotImplementedException("error Can't found currentStorage on PuzzlePiece | PuzzlePiece.cs");
        }
    }

    private void unlockDoor() 
    {
        Door reffDoor = useToUnlock.GetComponent<Door>();
        if (reffDoor != null)
        {
            reffDoor.unlockDoor();
            //Destroy(this.gameObject);
            this.gameObject.SetActive(false);
        }
        else 
        {
            throw new System.NotImplementedException("error Can't found door script on useToUnlock | PuzzlePiece.cs");
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Use();
        print("check");
    }
}
