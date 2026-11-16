using UnityEngine;

public class DieUI : MonoBehaviour
{
    public void ReturnToMainmenu()
    {
        GameManager.Instance.LoadMainMenuScene();
        gameObject.SetActive(false);
    }

    public void Retry()
    {
        Debug.Log("Please do this.");
        throw new System.NotImplementedException();
    }
}
