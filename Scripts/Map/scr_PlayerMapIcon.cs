using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scr_PlayerMapIcon : MonoBehaviour
{
    public GameObject player;
    public Rigidbody rb;
    public float mapScaleToRealMap;
    public Transform tf, miniMapTF;
    public Vector3 spawnPosition, playerMovement;

    public static scr_PlayerMapIcon instance;

    public void Awake()
    {
        instance = this;
    }

    public void FixedUpdate()
    {
        if (scr_GameManager.instance.isPlay == true)
        {
            Rotate();

            // moves the player and mini map position
            playerMovement = new Vector3(tf.position.x, -0.5f, tf.position.z);
            miniMapTF.position = playerMovement;
        }
    }

        
    public void Rotate() 
    {     
        // rotates the player position based on mouse input
        tf.Rotate(new Vector3(0, Input.GetAxis("Mouse X"), 0));  
    }
}
