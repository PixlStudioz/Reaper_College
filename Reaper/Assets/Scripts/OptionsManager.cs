using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OptionsManager : MonoBehaviour
{
    public Slider volumeSlider;

    private bool swappedControls = false;

    void Start()
    {
        // Load saved volume
        volumeSlider.value = PlayerPrefs.GetFloat("Volume", 1f);
        AudioListener.volume = volumeSlider.value;
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("Volume", value);
    }

    public void SwapKeys()
    {
        swappedControls = !swappedControls;
        PlayerPrefs.SetInt("SwappedControls", swappedControls ? 1 : 0);

        Debug.Log("Controls swapped: " + swappedControls);
    }

    public void Back()
    {
        SceneManager.LoadScene("TitleScene");
    }

    public static bool IsSwapped()
    {
        return PlayerPrefs.GetInt("SwappedControls", 0) == 1;
    }
}