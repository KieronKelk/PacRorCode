using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scr_Door : MonoBehaviour
{
    public void OnTriggerEnter(Collider other)
    {
        // player enters door area
        if (other.tag == "Player")
        {
            scr_GameManager.instance.isEnteredDoorArea = true;
            scr_GameManager.instance.OnEnterDoorArea();
        }
    }

    public void OnTriggerExit(Collider other)
    {
        // player exits door area
        if (other.tag == "Player")
        {
            scr_GameManager.instance.isEnteredDoorArea = false;
        }
    }

    public void Update()
    {
        // player tries opening door
        if (Input.GetKeyDown(KeyCode.E) && scr_GameManager.instance.isEnteredDoorArea == true)
        {
            scr_GameManager.instance.ClickedOnDoor();
        }
    }
}
