using UnityEngine;

public class ShowEnding : MonoBehaviour
{
    private void OnEnable()
    {
        Time.timeScale = 0f;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Time.timeScale = 1f;
        UIManager.Instance.winUI.SetActive(true);
    }
}
