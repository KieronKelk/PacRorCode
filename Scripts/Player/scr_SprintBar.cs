using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class scr_SprintBar : MonoBehaviour
{
    public Image staminaBar;

    public void Update()
    {
        // sets the stamina bar value 
        staminaBar.fillAmount = scr_PlayerMovement.instance.stamina / scr_PlayerMovement.instance.maxStamina;
    }
}
