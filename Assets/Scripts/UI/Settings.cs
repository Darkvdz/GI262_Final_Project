using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    public Slider slider;

    private void Update()
    {
        AudioManager.Instance.data.GlobalVolume = slider.value;
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
