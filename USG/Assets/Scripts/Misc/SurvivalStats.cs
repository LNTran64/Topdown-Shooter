using TMPro;
using UnityEngine;

public class SurvivalStats : MonoBehaviour
{
    public TextMeshProUGUI latest;
    public TextMeshProUGUI highest;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (PlayerPrefs.HasKey("Endless Score"))
        {
            latest.text = "Latest Score: " + PlayerPrefs.GetInt("Endless Score");
        }
        if (PlayerPrefs.HasKey("Survival Highest Score"))
        {
            highest.text = "Highest Score: " + PlayerPrefs.GetInt("Survival Highest Score");
        }
    }
}

//Script created by Linh Tran