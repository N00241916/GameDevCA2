using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    public Transform teleportTarget;
    public GameObject thePlayer;
    public static bool horsesCollected = false;
    [SerializeField] GameObject deniedText;
    public GameObject rewardHorse;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("teleportTarget" + teleportTarget);
        Debug.Log("player" + thePlayer);
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (teleportTarget.name == "HomeTo")
            {
                if (horsesCollected == true)
                {
                    thePlayer.transform.position = teleportTarget.position;
                    if(OldHorse.activeBool == false)
                    {
                        rewardHorse.SetActive(true);
                    }

                    Debug.Log("Teleported to: " + teleportTarget.position);
                }
                else
                {
                    deniedText.SetActive(true);
                }
            }
            else
            {
                thePlayer.transform.position = teleportTarget.position;

                Debug.Log("Teleported to: " + teleportTarget.position);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            if(teleportTarget.name == "HomeTo")
            {
                deniedText.SetActive(false);
            }
        }
    }
}