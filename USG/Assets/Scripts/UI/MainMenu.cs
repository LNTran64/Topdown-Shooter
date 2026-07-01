using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField]
    GameObject setting_panel;

    [SerializeField]
    GameObject help_panel;

    [SerializeField]
    GameObject stats_panel;

    [SerializeField]
    GameObject survival_stats_panel;

    [SerializeField]
    GameObject locked_panel;

    [SerializeField]
    GameObject padlock;

    [SerializeField]
    GameObject padlock2;
    void Start()
    {
        stats_panel.SetActive(false);
        setting_panel.SetActive(false);
        help_panel.SetActive(false);
        survival_stats_panel.SetActive(false);
        locked_panel.SetActive(false);
        VolumeSettings.instance.SetMusicVolume();
        VolumeSettings.instance.SetSFXVolume();
        if (PlayerPrefs.HasKey("Highest Score") == false)
        {
            PlayerPrefs.SetInt("Highest Score", 0);
        }
        if (PlayerPrefs.HasKey("Survival Highest Score") == false)
        {
            PlayerPrefs.SetInt("Survival Highest Score", 0);
        }
        if (PlayerPrefs.HasKey("Campaign Complete") == false || (PlayerPrefs.GetString("Campaign Complete") == "No"))
        {
            PlayerPrefs.SetString("Campaign Complete", "No");
            padlock.SetActive(true);
        }
        if (PlayerPrefs.GetString("Campaign Complete") == "Yes")
        {
            padlock.SetActive(false);
        }
    }
    public void PlayNew()
    {
        UIScreen.Paused = false;
        Time.timeScale = 1f;
        PlayerPrefs.SetInt("Level 1 Score", 0);
        PlayerPrefs.SetInt("Level 2 Score", 0);
        PlayerPrefs.SetInt("Level 3 Score", 0);
        PlayerPrefs.SetInt("Level 4 Score", 0);
        PlayerPrefs.SetInt("Level 5 Score", 0);
        SceneManager.LoadScene("Level_1");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void LoadGame()
    {
        if (PlayerPrefs.HasKey("Level"))
        {
            SceneManager.LoadScene(PlayerPrefs.GetInt("Level"));
        }
    }

    public void SurvivalMode()
    {
        if (PlayerPrefs.HasKey("Campaign Complete"))
        {
            if (PlayerPrefs.GetString("Campaign Complete") != "Yes")
            {
                locked_panel.SetActive(true);
            }
            else
            {
                PlayerPrefs.SetInt("Endless Score", 0);
                SceneManager.LoadScene("Endless");
            }
        }
    }

    public void Setpadlock()
    {
        if(PlayerPrefs.GetString("Campaign Complete") != "Yes")
        {
            padlock.SetActive(true);
        }
    }
    public void Setpadlock2() {
        if(PlayerPrefs.GetString("Campaign Complete") != "Yes")
        {
            padlock2.SetActive(true);
        }
    }
}

//Script Created by Linh Tran