using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Play1p: MonoBehaviour
{

    public void PlayGame()
    {
        Debug.Log("Playgame was pressed");

        // Moves us to the Game Scene
        SceneManager.LoadScene("1p");
    }
}
