using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private Image loadingImage;
    private Color color;
    public bool Cansent { get; private set; } = false;

    private void OnEnable()
    {
        color.a = 0f;
        loadingImage.color = color;
        Cansent = false;
    }

    private void OnDisable()
    {
        color.a = 0f;
        loadingImage.color = color;
        Cansent = false;
    }

    private void Start()
    {
        StartCoroutine(FadeInCoroutine());
    }

    private IEnumerator FadeInCoroutine()
    {
        Debug.Log("Loading.");
        while (loadingImage.color.a < 1f)
        {
            color.a += 1 * Time.fixedTime;
            loadingImage.color = color;
        }
        Cansent = true;
        yield return null;
    }

    public IEnumerator FadeOutCoroutine()
    {
        yield return new WaitForSeconds(1f);
        while (color.a < 1f)
        {
            color.a -= 1 * Time.fixedTime;
            loadingImage.color = color;
        }
        gameObject.SetActive(false);
    }
}
