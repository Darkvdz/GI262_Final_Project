using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private Image loadingImage;
    private Color color;
    public bool CanSent { get; private set; } = false;

    private void OnEnable()
    {
        color.a = 0f;
        loadingImage.color = color;
        CanSent = false;
    }

    private void OnDisable()
    {
        color.a = 0f;
        loadingImage.color = color;
        CanSent = false;
    }

    private void Start()
    {
        StartCoroutine(FadeInCoroutine());
    }

    private IEnumerator FadeInCoroutine()
    {
        // Debug.Log("Loading.");
        while (loadingImage.color.a < 1f)
        {
            color.a += 1 * Time.unscaledDeltaTime;
            loadingImage.color = color;
            yield return null;
        }
        CanSent = true;
    }

    public IEnumerator FadeOutCoroutine()
    {
        // Debug.Log("Fade out");
        yield return new WaitForSecondsRealtime(1f);
        while (loadingImage.color.a > 0f)
        {
            color.a -= 1 * Time.unscaledDeltaTime;
            loadingImage.color = color;
            yield return null;
        }
        gameObject.SetActive(false);
    }
}
