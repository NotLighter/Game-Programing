using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCollision : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D hitter)
    {

        if (hitter.gameObject.name == "Enemy")
        {
            Destroy(gameObject);
            ExitGame();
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
