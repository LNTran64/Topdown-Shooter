using TMPro;
using UnityEngine;

public class CurrentStats : MonoBehaviour
{
    public TextMeshProUGUI lvl_1;
    public TextMeshProUGUI lvl_2;
    public TextMeshProUGUI lvl_3;
    public TextMeshProUGUI lvl_4;
    public TextMeshProUGUI lvl_5;
    public TextMeshProUGUI highest;
    public GameObject lockpanel;
    public GameObject padlock;
    public GameObject survival_stats_panel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (PlayerPrefs.HasKey("Level 1 Score"))
        {
            lvl_1.text = "Level 1: " + PlayerPrefs.GetInt("Level 1 Score");
        }
        if (PlayerPrefs.HasKey("Level 2 Score"))
        {
            lvl_2.text = "Level 2: " + PlayerPrefs.GetInt("Level 2 Score");
        }
        if (PlayerPrefs.HasKey("Level 3 Score"))
        {
            lvl_3.text = "Level 3: " + PlayerPrefs.GetInt("Level 3 Score");
        }
        if (PlayerPrefs.HasKey("Level 4 Score"))
        {
            lvl_4.text = "Level 4: " + PlayerPrefs.GetInt("Level 4 Score");
        }
        if (PlayerPrefs.HasKey("Level 5 Score"))
        {
            lvl_5.text = "Level 5: " + PlayerPrefs.GetInt("Level 5 Score");
        }
        if (PlayerPrefs.HasKey("Highest Score"))
        {
            highest.text = "Highest Score: " + PlayerPrefs.GetInt("Highest Score");
        }
        if (PlayerPrefs.GetString("Campaign Complete") != "Yes")
        {
            padlock.SetActive(true);
        }
        else
        {
            padlock.SetActive(false);
        }
    }

    public void survive_stats()
    {
        if (PlayerPrefs.HasKey("Campaign Complete"))
        {
            if (PlayerPrefs.GetString("Campaign Complete") != "Yes")
            {
                lockpanel.SetActive(true);
            }
            else
            {
                survival_stats_panel.SetActive(true);
                gameObject.SetActive(false);
            }
        }
    }
}
