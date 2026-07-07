using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scr_TaserPickUp : MonoBehaviour
{
    public GameObject taserPickUp;
    public void OnTriggerEnter(Collider other)
    {
        // player gains taser ammo and disables taser pick up
        if (other.tag == "Player")
        {
            scr_PlayerManager.instance.taserAmmo += 1;
            taserPickUp.SetActive(false);
        }
    }
}
