using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryScreen : MonoBehaviour
{
    int final_score;
    public TextMeshProUGUI score_display;
    public TextMeshProUGUI high_score_display;
    void Start()
    {
        UIScreen.Paused = false;
        Time.timeScale = 1f;
        if (PlayerPrefs.HasKey("Level 1 Score") && PlayerPrefs.HasKey("Level 2 Score")
        && PlayerPrefs.HasKey("Level 3 Score") && PlayerPrefs.HasKey("Level 4 Score")
        && PlayerPrefs.HasKey("Level 5 Score"))
        {
            final_score = PlayerPrefs.GetInt("Level 1 Score") + PlayerPrefs.GetInt("Level 2 Score") +
            PlayerPrefs.GetInt("Level 3 Score") + PlayerPrefs.GetInt("Level 4 Score") +
            PlayerPrefs.GetInt("Level 5 Score");
            score_display.text = "Final Score: " + final_score;
            if (final_score > PlayerPrefs.GetInt("Highest Score"))
            {
                PlayerPrefs.SetInt("Highest Score", final_score);
            }
            high_score_display.text = "Highest Score: " + PlayerPrefs.GetInt("Highest Score");
        }
        PlayerPrefs.SetString("Campaign Complete", "Yes");
    }
    public void PlayNew()
    {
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

    public void ExitToMenu()
    {
        SceneManager.LoadScene("TitleScreen");
    }
}

//Script Created by Linh Tran