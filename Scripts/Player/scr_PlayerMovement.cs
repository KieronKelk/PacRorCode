using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scr_PlayerMovement : MonoBehaviour
{
    // variables and objects used for movement
    public Transform tf;
    public Rigidbody rb;
    public Vector3 playerMovement;
    public Quaternion rotationMovement;
    public float tflocalScaleY;
    public float tfPositionY;
    public float walkSpeed;
    public float sprintSpeed;
    public float crouchSpeed;
    public float stamina;
    public float maxStamina;
    public bool isSprinting;
    public bool isCrouching;
    public GameObject sprintUI;

    // creates an instance of the script
    public static scr_PlayerMovement instance;

    public void Awake()
    {
        // tells Unity the instance of this script is this script
        instance = this;
    }


    public void FixedUpdate()
    {
        // if the game is currently playing, it gets the players inputs on the horizontal and vertical axes. If the player is not sprinting then it is timesed by the walking speed, overwise it's timesed by the sprinting speed if that is true and same with crouching.
        // Then if the player is sprinting, the stamina slowly decreases overtime, if the player isn't sprinting then sprinting regenerats till the max is reached
        if (scr_GameManager.instance.isPlay == true)
        {
            playerMovement = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
            playerMovement = tf.rotation * playerMovement;
           // rotationMovement = new Quaternion(Input.GetAxis("Mouse.X"), 0f, 0f, 0f);
           // tf.rotation = rotationMovement;
            if (isSprinting == false && isCrouching == false)
            {
                rb.velocity = playerMovement * walkSpeed * Time.deltaTime;
            }
            else if (isSprinting == true)
            {
                rb.velocity = playerMovement * sprintSpeed * Time.deltaTime;
            }
            else if (isCrouching == true)
            {
                rb.velocity = playerMovement * crouchSpeed * Time.deltaTime;
            }

            if (isSprinting == true)
            {
                stamina -= Time.fixedDeltaTime;
                if (stamina <= 0)
                {
                    sprintUI.SetActive(false);
                    isSprinting = false;
                }
            }
            else if (stamina < maxStamina)
            {
                stamina += Time.fixedDeltaTime;
            }
            else if (stamina > maxStamina)
            {
                stamina = maxStamina;
            }
        }
    }

    public void Update()
    {
        // if the player presses the shift key then they start sprinting and if they are crouching then crouching is stopped and the position and scale is set back to normal. If the button is pressed and the player is sprinting then sprinting is disabled
        if (scr_GameManager.instance.isPlay == true)
        {
            Rotate();
            if (Input.GetKeyDown(KeyCode.RightShift) || Input.GetKeyDown(KeyCode.LeftShift))
            {
                if (isSprinting == true)
                {
                    sprintUI.SetActive(false);
                    isSprinting = false;
                }
                else
                {
                    isSprinting = true;
                    sprintUI.SetActive(true);
                    if (isCrouching == true)
                    {
                        isCrouching = false;
                        tflocalScaleY = tf.localScale.y;
                        tf.localScale = new Vector3(tf.localScale.x, tflocalScaleY * 2f, tf.localScale.z);
                        tfPositionY = tf.position.y;
                        tf.position = new Vector3(tf.position.x, 0.35f, tf.position.z);
                    }
                }
            }
            // if the player presses the C key then they start to crouch if already not which makes the character smaller but stays at the same position . Otherwise the player stands back up to normal scale and the same height
            else if (Input.GetKeyDown(KeyCode.C))
            {
                if (isCrouching == true)
                {
                    isCrouching = false;
                    tflocalScaleY = tf.localScale.y;
                    tf.localScale = new Vector3(tf.localScale.x, tflocalScaleY * 2f, tf.localScale.z);
                    tfPositionY = tf.position.y;
                    tf.position = new Vector3(tf.position.x, 0.35f, tf.position.z);
                }
                else
                {
                    isCrouching = true;
                    sprintUI.SetActive(false);
                    isSprinting = false;
                    tflocalScaleY = tf.localScale.y;
                    tf.localScale = new Vector3(tf.localScale.x, tflocalScaleY / 2f, tf.localScale.z);
                    // tfPositionY = tf.position.y;
                    tf.position = new Vector3(tf.position.x, 0.18f, tf.position.z);
                }
            }
        }
    }

    public void Rotate()
    {
        // rotates player based on mouse input
        tf.Rotate(new Vector3(0, Input.GetAxis("Mouse X")*4f, 0));
    }
}
