using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PuzzlePiece : ItemBase, IPointerClickHandler
{

    public List<GameObject> useToUnlock;
    public bool isEvent = false;
    public bool isPaper = false;

    public override void Use()
    {
        if (!isPaper)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayAudio("ชื่อเสียงเก็บกุญแจ");
            }

            unlockDoor();
        }
        else 
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayAudio("ชื่อเสียงเก็บกระดาษ");
            }

            Player.Instance.haveNumber = true;
            GameManager.Instance.currentStorage.haveKey = false;
            this.gameObject.SetActive(false);
        }

        if (isEvent)
        {
            UIManager.Instance.StorageUI.SetActive(false);
            UIManager.Instance.Key1_UI.SetActive(false);
            Player.Instance.canMove = true;
        }

        if (GameManager.Instance.currentStorage != null)
        {
            GameManager.Instance.currentStorage.haveKey = false;
        }
        else if (isPaper || isEvent) 
        {
            this.gameObject.SetActive(false);
        }
        else 
        {
            throw new System.NotImplementedException("error Can't found currentStorage on PuzzlePiece | PuzzlePiece.cs");
        }
    }

    private void unlockDoor() 
    {
        foreach (GameObject go in useToUnlock)
        {
            Door reffDoor = go.GetComponent<Door>();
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
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Use();
        //print("check");
    }
}
