using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class ItemBehaviour : MonoBehaviour
{
    //variable for GameManager, instance of GameBehaviour
    public GameBehaviour GameManager;

    [SerializeField] GameObject uiDisplay;

    private Coroutine displayTime;

    private void Start()
    {
        //you could also drag this into the inspector
        GameManager = GameObject.Find("GameManager").GetComponent<GameBehaviour>();

    }

    //this event will be triggered when colliding with a RigidBody
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Player")
        {
            if (GameManager._itemsCollected < 5)
            {
                Debug.Log("Horse collected!");
                //update GameManager
                GameManager.Items += 1;
                
                GameManager.StartCoroutine(Timer(3f));
                Destroy(this.transform.gameObject);
            }
            else
            {
                Debug.Log("Horse collected!");
                //update GameManager
                GameManager.Items += 1;
                
                Destroy(this.transform.gameObject);
            }
        }
    }

    

    public IEnumerator Timer(float timetime)
    {
        uiDisplay.SetActive(true);
        yield return new WaitForSeconds(timetime);
        uiDisplay.SetActive(false);
    }
}

