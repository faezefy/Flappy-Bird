using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class score : MonoBehaviour
{
    public static score instance;
    public TextMeshProUGUI CurrentScoreText;
    public TextMeshProUGUI HighScoreText;
    private int Score;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        CurrentScoreText.text = Score.ToString();
        HighScoreText.text = PlayerPrefs.GetInt("HighScore", 0).ToString();
        UpdateHighScore();
    }



    public void UpdateHighScore()
    {
        if (Score > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore", Score);
            PlayerPrefs.Save();
            HighScoreText.text = Score.ToString();
        }
    }
    public void UpdateScore() {
        Score++;
        CurrentScoreText.text = Score.ToString();
        UpdateHighScore();
    }
}
