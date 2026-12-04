using UnityEngine;

public class MainMenuController : MonoBehaviour

 
{
    [Header("Buttons")]
    private GameObject PlayButton;
    private GameObject SettingsButton;
    private GameObject AboutButton;


    private void PlayButton()
    {
        MainMenuPanel.SetActive(false);
    }

    
    private void OpenSettings()
    {
        MainMenuPanel.SetActive(false);
        SettingsButton.SetActive(true);
    }

    
    private void OpenAbout()
    {
        MainMenuPanel.SetActive(false);
        AboutButton.SetActive(true);
    }

   
}
