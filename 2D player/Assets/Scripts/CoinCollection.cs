using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinCollection : MonoBehaviour
{
    public static int count = 0;

    private void OnCollisionEnter2D(Collision2D hitter)
    {
        if (hitter.gameObject.name == "Player")
        {
            count++;
            Debug.Log("Coins: " + count);

            Destroy(gameObject);

            if (count == 3)
            {
                ExitGame();
                Debug.Log("exited");
            }
        }
    }

    private void ExitGame()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }
}

