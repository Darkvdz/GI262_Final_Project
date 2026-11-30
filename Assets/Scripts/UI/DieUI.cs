using UnityEngine;

public class DieUI : MonoBehaviour
{
    private void OnEnable()
    {
        Time.timeScale = 0f;
    }

    public void ReturnToMainmenu()
    {
        GameManager.Instance.LoadMainMenuScene();
        gameObject.SetActive(false);
    }

    public void Retry()
    {
        Player.Instance.Respawn();
        Time.timeScale = 1f;
        gameObject.SetActive(false);
    }
}
