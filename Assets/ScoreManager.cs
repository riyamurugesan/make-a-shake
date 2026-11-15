using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;
    private int scoreInt = 0;

    public void IncreaseScore()
    {
        scoreInt += 100;
        scoreText.text = "SCORE: " + scoreInt.ToString();
    }

    public void DecreaseScore()
    {
        scoreInt -= 100;
        scoreText.text = "SCORE: " + scoreInt.ToString();
    }
}
