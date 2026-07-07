using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scr_PlayerManager : MonoBehaviour
{
    public static scr_PlayerManager instance;

    public float taserAmmo;
    public float enemyFrozenTimer;
    public float baseEnemyFrozenTimer;
    public bool taserUsed;

    public void Awake()
    {
        instance = this;
    }

    public void Update()
    {
        // freezes enemy, using a taser ammo
        if (Input.GetKeyDown(KeyCode.E) && taserAmmo >= 1 && scr_GameManager.instance.isEnteredDoorArea == false)
        {
            taserAmmo -= 1;
            FreezeEnemy();
        }

        // enemy frozen timer
        if (taserUsed == true && scr_GameManager.instance.isPlay == true)
        {
            enemyFrozenTimer -= Time.deltaTime;

            // enemy can move again
            if (enemyFrozenTimer <= 0)
            {
                taserUsed = false;
                scr_PacManMovement.instance.movementAllowed = true;
            }
        }
    }

    public void FreezeEnemy()
    {

        // stops enemy moving and sets enemy state to not chasing player
        enemyFrozenTimer = baseEnemyFrozenTimer;
        scr_PacManMovement.instance.movementAllowed = false;
        taserUsed = true;
        scr_PacManMovement.instance.beginChase = false;
        scr_PacManMovement.instance.inChase = false;
        scr_PacManMovement.instance.searchMode = false;
        scr_PacManMovement.instance.normalMode = true;
    }
}
