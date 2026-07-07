using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class scr_Key : MonoBehaviour
{
    public bool keyPickedUp;

    // pick key up and destroys key
    public void OnTriggerEnter (Collider other)
    {
        if (other.tag == "Player" && keyPickedUp == false)
        {
            keyPickedUp = true;
            scr_AudioManager.instance.keyPickUp.start();
            scr_GameManager.instance.numOfKeysPickedUp += 1;
            scr_GameManager.instance.KeyPickedUp();
            Destroy(gameObject);
        }
    }

    // key is destroyed as game no longer in play
    public void Update()
    {
        if (scr_GameManager.instance.isPlay == false)
        {
            Destroy(gameObject);
        }
    }
}
