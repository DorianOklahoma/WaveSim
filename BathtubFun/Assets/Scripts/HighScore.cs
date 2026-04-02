using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HighScore : MonoBehaviour
{
    static private TMP_Text _UI_TEXT;
    static private int _SCORE = 100;
    static private string difficulty = "EasyHighScore";

    private TMP_Text txtCom;

    void Awake()
    {
        if (GameController.difficultyLevel == 1)
        {
            difficulty = "EasyHighScore";
        }
        else if (GameController.difficultyLevel == 2)
        {
            difficulty = "MediumHighScore";
        }
        else if (GameController.difficultyLevel == 3)
        {
            difficulty = "HardHighScore";
        }
        _UI_TEXT = GetComponent<TMP_Text>();

        if (!PlayerPrefs.HasKey(difficulty))
        {
            PlayerPrefs.SetInt(difficulty, 100);
        }

        SCORE = PlayerPrefs.GetInt(difficulty);
    }

    static public int SCORE
    {
        get {return _SCORE;}
        private set
        {
            _SCORE = value; 
            PlayerPrefs.SetInt(difficulty, value);
            if (_UI_TEXT != null)
            {
                _UI_TEXT.text = "High Score: " + value.ToString( "#,0" );
            }
        }
    }

    static public void TRY_SET_HIGH_SCORE( int scoreToTry )
    {
        if ( scoreToTry <= SCORE ) return;
        SCORE = scoreToTry;
    }

    [Tooltip("Check this box to reset the HighScore in PlayerPrefs")]
    public bool resetHighScoreNow = false;

    void OnValidate()
    {
        if (resetHighScoreNow)
        {
            resetHighScoreNow = false;
            PlayerPrefs.SetInt( "EasyHighScore", 100 );
            PlayerPrefs.SetInt( "MediumHighScore", 100 );
            PlayerPrefs.SetInt( "HardHighScore", 100 );
            Debug.LogWarning( "PlayerPrefs HighScore reset to 1,00." );
        }
    }
}
