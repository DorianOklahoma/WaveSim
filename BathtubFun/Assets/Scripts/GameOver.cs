using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class GameOver : MonoBehaviour
{
    public GameObject rowBoatPrefab;
    public GameObject tugBoatPrefab;

    void Start()
    {
        if (GameController.difficultyLevel == 1)
        {
            Instantiate(rowBoatPrefab, new Vector3(-4.970855f, 4.135532f, 2.467455f), Quaternion.identity);
        } else if (GameController.difficultyLevel == 2)
        {
            Instantiate(tugBoatPrefab, new Vector3( -4.970855f, 4.135532f, 2.467455f), Quaternion.identity);
        }
    }

    public void backToMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
    }
}
