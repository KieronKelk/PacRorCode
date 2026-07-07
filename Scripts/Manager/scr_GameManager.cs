using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class scr_GameManager : MonoBehaviour
{
    public bool isPlay;

    public GameObject mainMenu, inGame, gameOverLose, gameOverWin;
    public GameObject[] taserPickUp;
    public Vector3[] keySpawns;
    public bool[] isKeySpawnedAtLocation;
    public Vector3 playerSpawn, pacManSpawn;
    public float numOfKeysPickedUp, totalKeys;
    public bool isEnteredDoorArea;
    public GameObject yellowKey, greenKey, blueKey, redKey;
    public bool isYellowKey, isGreenKey, isBlueKey, isRedKey;

    public TMP_Text announcementText;
    public GameObject announcementTextUI, door;

    // creates an instance of this script
    public static scr_GameManager instance;

    public void Awake()
    {
        // tells Unity this is the instance of this script
        instance = this;
    }

    public void Quit()
    {
        // shuts down application
        scr_AudioManager.instance.buttonPress.start();
        Application.Quit();
    }

    public void StartGame()
    {
        // sets values to game start state
        isYellowKey = false;
        isGreenKey = false;
        isBlueKey = false;
        isRedKey = false;
        scr_AudioManager.instance.buttonPress.start();
        scr_PlayerMapIcon.instance.miniMapTF.position = new Vector3(scr_PlayerMapIcon.instance.spawnPosition.x, scr_PlayerMapIcon.instance.spawnPosition.y, scr_PlayerMapIcon.instance.spawnPosition.z);
        inGame.SetActive(true);
        door.SetActive(true);
        isPlay = true;
        isEnteredDoorArea = false;
        scr_PlayerMovement.instance.tf.position = playerSpawn;
        scr_PacManMovement.instance.tf.position = pacManSpawn;
        mainMenu.SetActive(false);
        gameOverLose.SetActive(false);
        gameOverWin.SetActive(false);
        announcementTextUI.SetActive(false);
        scr_PacManMovement.instance.movementAllowed = true;
        numOfKeysPickedUp = 0;

        // sets all tasers to visible
        for (int i = 0; i < taserPickUp.Length; i++)
        {
            taserPickUp[i].SetActive(true);
        }

        // sets no key spawned at any location
        for (int c = 0; c < isKeySpawnedAtLocation.Length; c++)
        {
            isKeySpawnedAtLocation[c] = false;
        }

        // spwans keys at randomn location
        for (int b = 0; b < totalKeys; b++)
        {
            int keyLocation = Random.Range(0, isKeySpawnedAtLocation.Length);
            if (isKeySpawnedAtLocation[keyLocation] == false)
            {
                Debug.Log(keyLocation);
                if (isYellowKey == false)
                {
                    isKeySpawnedAtLocation[keyLocation] = true;
                    isYellowKey = true;
                    Instantiate(yellowKey, keySpawns[keyLocation], Quaternion.identity);
                }
                else if (isBlueKey == false)
                {
                    isKeySpawnedAtLocation[keyLocation] = true;
                    isBlueKey = true;
                    Instantiate(blueKey, keySpawns[keyLocation], Quaternion.identity);
                }
                else if (isRedKey == false)
                {
                    isKeySpawnedAtLocation[keyLocation] = true;
                    isRedKey = true;
                    Instantiate(redKey, keySpawns[keyLocation], Quaternion.identity);
                }
                else if (isGreenKey == false)
                {
                    isKeySpawnedAtLocation[keyLocation] = true;
                    isGreenKey = true;
                    Instantiate(greenKey, keySpawns[keyLocation], Quaternion.identity);
                }
            }
            else
            {
                for (int k = 0; k < isKeySpawnedAtLocation.Length; k++)
                {
                    keyLocation = k;
                    if (isKeySpawnedAtLocation[k] == false)
                    {
                        Debug.Log(k);
                        if (isYellowKey == false)
                        {
                            isKeySpawnedAtLocation[k] = true;
                            isYellowKey = true;
                            Instantiate(yellowKey, keySpawns[keyLocation], Quaternion.identity);
                        }
                        else if (isBlueKey == false)
                        {
                            isKeySpawnedAtLocation[k] = true;
                            isBlueKey = true;
                            Instantiate(blueKey, keySpawns[keyLocation], Quaternion.identity);
                        }
                        else if (isRedKey == false)
                        {
                            isKeySpawnedAtLocation[k] = true;
                            isRedKey = true;
                            Instantiate(redKey, keySpawns[keyLocation], Quaternion.identity);
                        }
                        else if (isGreenKey == false)
                        {
                            isKeySpawnedAtLocation[k] = true;
                            isGreenKey = true;
                            Instantiate(greenKey, keySpawns[keyLocation], Quaternion.identity);
                        }
                    }
                }
            }
        }
    }

    public void Lose()
    {
        // sets variables to lose state
        scr_PlayerMapIcon.instance.miniMapTF.position = new Vector3(scr_PlayerMapIcon.instance.spawnPosition.x, scr_PlayerMapIcon.instance.spawnPosition.y, scr_PlayerMapIcon.instance.spawnPosition.z);
        scr_AudioManager.instance.currentMusic = 0.7f;
        scr_AudioManager.instance.music.setParameterByName("CurrentMusic", scr_AudioManager.instance.currentMusic);
        numOfKeysPickedUp = 0;
        isEnteredDoorArea = false;
        scr_PacManMovement.instance.movementAllowed = false;
        scr_PlayerMovement.instance.tf.position = playerSpawn;
        scr_PacManMovement.instance.tf.position = pacManSpawn;
        gameOverLose.SetActive(true);
        door.SetActive(false);
        announcementTextUI.SetActive(false);
        isPlay = false;
        inGame.SetActive(false);
        for (int i = 0; i <= isKeySpawnedAtLocation.Length; i++)
        {
            isKeySpawnedAtLocation[i] = false;
        }
    }

    public void Win()
    {
        // sets variables to win state
        scr_PlayerMapIcon.instance.miniMapTF.position = new Vector3(scr_PlayerMapIcon.instance.spawnPosition.x, scr_PlayerMapIcon.instance.spawnPosition.y, scr_PlayerMapIcon.instance.spawnPosition.z);
        scr_AudioManager.instance.currentMusic = 0.9f;
        scr_AudioManager.instance.music.setParameterByName("CurrentMusic", scr_AudioManager.instance.currentMusic);
        numOfKeysPickedUp = 0;
        isEnteredDoorArea = false;
        scr_PacManMovement.instance.movementAllowed = false;
        scr_PlayerMovement.instance.tf.position = playerSpawn;
        scr_PacManMovement.instance.tf.position = pacManSpawn;
        gameOverWin.SetActive(true);
        door.SetActive(false);
        announcementTextUI.SetActive(false);
        isPlay = false;
        inGame.SetActive(false);
        for (int i = 0; i <= isKeySpawnedAtLocation.Length; i++)
        {
            isKeySpawnedAtLocation[i] = false;
        }
    }

    public void KeyPickedUp()
    {
        // announces how many keys are left
        announcementTextUI.SetActive(true);
        announcementText.text = "" + numOfKeysPickedUp + "/" + totalKeys + " picked up";
        StartCoroutine(announcementTextDelay());
    }

    public void ClickedOnDoor()
    {
        // disables door if enough keys are picked up
        if (numOfKeysPickedUp >= totalKeys)
        {
            door.SetActive(false);
        }

        // tells player how many keys are needed
        else
        {
            float keysNeeded = totalKeys - numOfKeysPickedUp;
            announcementTextUI.SetActive(true);
            announcementText.text = "You need " + keysNeeded + " to open the door";
            StartCoroutine(announcementTextDelay());
        }
    }

    public void OnEnterDoorArea()
    {
        // tells player button to open the door
        announcementTextUI.SetActive(true);
        announcementText.text = "Press E to interact with door";
        StartCoroutine(announcementTextDelay());
    }

    // every 2 seconds disable the displayed text
    public IEnumerator announcementTextDelay()
    {
        yield return new WaitForSeconds(2f);
        announcementTextUI.SetActive(false);
    }
}
