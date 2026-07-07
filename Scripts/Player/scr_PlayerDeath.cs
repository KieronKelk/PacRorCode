using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scr_PlayerDeath : MonoBehaviour
{
    public void OnTriggerEnter (Collider other)
    {
        // triggers game over
        if (other.tag == "Enemy")
        {
            scr_GameManager.instance.Lose();
        }
    }
}
