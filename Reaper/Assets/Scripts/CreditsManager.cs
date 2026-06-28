using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsManager : MonoBehaviour
{
    public void BackToTitle()
    {
        SceneManager.LoadScene("TitleScene");
    }

    public void OpenMyX()
    {
        Application.OpenURL("https://x.com/AshiraMoro");
    }

    public void OpenHQC()
    {
        Application.OpenURL("https://x.com/hqcs_");
    }
}