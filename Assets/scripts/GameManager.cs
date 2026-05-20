using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public player player;
    public enemycontroller[] enemies;
    public UIHandler ui;
    bool isEnding;

    // Start is called before the first frame update
    void Start()
    {
        if (player == null)
        {
            player = FindFirstObjectByType<player>();
        }

        if (ui == null)
        {
            ui = FindFirstObjectByType<UIHandler>();
        }

        enemies = FindObjectsByType<enemycontroller>(FindObjectsSortMode.None);
        player.ontalkedtoNPC += handletalkedtoNPC;
    }

    // Update is called once per frame
    void Update()
    {
        if (isEnding || player == null)
        {
            return;
        }

        if (player.currenthealth <= 0)
        {
            EndGame(false);
            return;
        }


    }

    void EndGame(bool isWin)
    {
        isEnding = true;

        if (ui != null)
        {
            if (isWin)
            {
                ui.DisplayWinScreen();
            }
            else
            {
                ui.DisplayLoseScreen();
            }
        }

        Invoke(nameof(ReloadScene), 3f);
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    bool AllEnemiesFixed()
    {
        if (enemies == null || enemies.Length == 0)
        {
            return false;
        }

        foreach (enemycontroller enemy in enemies)
        {
            if (enemy != null && enemy.isBroken)
            {
                return false;
            }
        }

        return true;
    }

    void handletalkedtoNPC()
    {
        if (AllEnemiesFixed())
        {
            EndGame(true);
        }else
        {
            ui.DisplayDialogue();
        }
    }

}
