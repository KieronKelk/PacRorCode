using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scr_Exit : MonoBehaviour
{
    public void OnTriggerEnter (Collider other)
    {
        // if player enters area and have all the keys, the player wins
        if (other.tag == "Player" && scr_GameManager.instance.numOfKeysPickedUp == scr_GameManager.instance.totalKeys)
        {
            scr_GameManager.instance.Win();
        }
    }
}
