using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIScreen : MonoBehaviour
{
    public static UIScreen instance;
    public static bool Paused;
    public GameObject PauseMenu;
    public GameObject GameOver;
    public GameObject StageClear;
    public TextMeshProUGUI bonus;
    void Awake()
    {
        instance = this;
        StageClear.SetActive(false);
        PauseMenu.SetActive(false);
        GameOver.SetActive(false);
        Time.timeScale = 1f;
        Paused = false;
        if (SceneManager.GetActiveScene().name != "Endless")
        {
            PlayerPrefs.SetInt("Level", SceneManager.GetActiveScene().buildIndex);
        }
        bonus.text = "";
    }

    void Update()
    {
        if (Items.Powered_Up)
        {
            bonus.text = "x2 Bonus Attack";
        }
        else
        {
            bonus.text = "";
        }
        if (Input.GetKeyDown(KeyCode.Escape) && Paused == false)
        {
            Pause();
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && Paused)
        {
            Resume();
        }
    }
    public void Pause()
    {
        PauseMenu.SetActive(true);
        Time.timeScale = 0f;
        Paused = true;
    }
    public void LevelClear()
    {
        if ((SceneManager.GetActiveScene().buildIndex + 1) < 6)
        {
            PlayerPrefs.SetInt("Level", SceneManager.GetActiveScene().buildIndex + 1);
        }
        UITracker.instance.SaveScore();
        UITracker.instance.Replace_High();
        StageClear.SetActive(true);
        Time.timeScale = 0f;
        Paused = true;
    }
    public void EndGame()
    {
        GameOver.SetActive(true);
        UITracker.instance.SaveScore();
        UITracker.instance.Replace_High();
        Time.timeScale = 0f;
    }
    public void NextLevel()
    {
        Paused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void Resume()
    {
        PauseMenu.SetActive(false);
        Time.timeScale = 1f;
        Paused = false;
    }

    public void Quit()
    {
        Paused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("TitleScreen");
    }
}

//Script created by Linh Tran