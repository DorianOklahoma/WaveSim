using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static int difficultyLevel = 1;
    // Start is called before the first frame update
    public void startTug()
    {
        difficultyLevel = 2;
        SceneManager.LoadScene("TugScene");
    }

    public void startRow()
    {
        difficultyLevel = 1;
        SceneManager.LoadScene("RowScene");
    }

}
