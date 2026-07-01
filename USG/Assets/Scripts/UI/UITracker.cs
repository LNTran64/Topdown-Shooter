using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UITracker : MonoBehaviour
{
    public static UITracker instance;
    public TextMeshProUGUI mark;
    public static int current_mark;
    public static int score;
    public TextMeshProUGUI total_score;
    private void Awake()
    {
        instance = this;
        current_mark = 15;
        score = 0;
    }

    void Start()
    {
        total_score.text = "Score: ";
        if (SceneManager.GetActiveScene().name == "Level_5")
        {
            mark.text = "Defeat the King";
        }
        else if (SceneManager.GetActiveScene().name != "Endless")
        {
            //Modified to display enemies remaining by Linh Tran
            mark.text = "Enemies To Defeat: " + current_mark.ToString();
        }
        else
        {
            mark.text = "Survive";
        }
    }

    public void MarkDownEnemy()
    {
        //Modified to decrease enemy count by Linh Tran
        current_mark -= 1;
        mark.text = "Enemies To Defeat: " + current_mark.ToString();
    }

    //Segments Created by Linh Tran
    public void Update()
    {
        if (SceneManager.GetActiveScene().name == "Level_5")
        {
            if (EnemyKing.KingDefeated)
            {
                UIScreen.instance.LevelClear();
            }
        }
        else if (current_mark <= 0 && SceneManager.GetActiveScene().buildIndex < 5)
        {
            mark.text = "Enemies to Defeat: 0";
            UIScreen.instance.LevelClear();
        }
    }

    public void AddScore(int added_point)
    {
        score += added_point;
        total_score.text = "Score: " + score;
    }

    public void SaveScore()
    {
        if (SceneManager.GetActiveScene().name == "Level_1")
        {
            PlayerPrefs.SetInt("Level 1 Score", score);
        }
        if (SceneManager.GetActiveScene().name == "Level_2")
        {
            PlayerPrefs.SetInt("Level 2 Score", score);
        }
        if (SceneManager.GetActiveScene().name == "Level_3")
        {
            PlayerPrefs.SetInt("Level 3 Score", score);
        }
        if (SceneManager.GetActiveScene().name == "Level_4")
        {
            PlayerPrefs.SetInt("Level 4 Score", score);
        }
        if (SceneManager.GetActiveScene().name == "Level_5")
        {
            PlayerPrefs.SetInt("Level 5 Score", score);
        }
        if (SceneManager.GetActiveScene().name == "Endless")
        {
            PlayerPrefs.SetInt("Endless Score", score);
        }
    }

    public void Replace_High()
    {
        if (PlayerPrefs.HasKey("Level 1 Score") && PlayerPrefs.HasKey("Level 2 Score")
        && PlayerPrefs.HasKey("Level 3 Score") && PlayerPrefs.HasKey("Level 4 Score")
        && PlayerPrefs.HasKey("Level 5 Score") && PlayerPrefs.HasKey("Highest Score"))
        {
            int high_score = PlayerPrefs.GetInt("Level 1 Score") + PlayerPrefs.GetInt("Level 2 Score") +
            PlayerPrefs.GetInt("Level 3 Score") + PlayerPrefs.GetInt("Level 4 Score") +
            PlayerPrefs.GetInt("Level 5 Score");
            if (high_score > PlayerPrefs.GetInt("Highest Score"))
            {
                PlayerPrefs.SetInt("Highest Score", high_score);
            }
        }
        if (PlayerPrefs.HasKey("Endless Score") && PlayerPrefs.HasKey("Survival Highest Score")) {
            if (PlayerPrefs.GetInt("Endless Score") > PlayerPrefs.GetInt("Survival Highest Score"))
            {
                PlayerPrefs.SetInt("Survival Highest Score", PlayerPrefs.GetInt("Endless Score"));
            }
        }
    }
}

//Rest of the script provided by Coco Code (https://www.youtube.com/watch?v=YUcvy9PHeXs)