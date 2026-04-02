using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    Camera mainCamera;
    // Start is called before the first frame update
    void Start()
    {
        Invoke("explode", 30f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Boat")
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameOver");
        }
        explode();
    }

    private void explode()
    {
        Camera.main.GetComponent<Spawner>().StartSpawning();
        Destroy(gameObject);
    }

}
