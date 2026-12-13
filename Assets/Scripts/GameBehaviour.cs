using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class GameBehaviour : MonoBehaviour
{
    //Win Button
    public GameObject WinTube;
    public TextMeshProUGUI mamaText;

    public int MaxItems = 5;
    //UI Textfields
    public TextMeshProUGUI HealthText, ItemText, ProgressText;
    public GameObject Progress;
    
    public int _itemsCollected = 0;
    private int _playerHP = 10;

    //base Text of textfields
    private string _ItemBaseText;
    private string _HealthBaseText;

    public GameObject rewardHorse;

    public void Start()
    {

        _ItemBaseText = ItemText.text;
        UpdateText(ItemText, _ItemBaseText, _itemsCollected);
        _HealthBaseText = HealthText.text;
        UpdateText(HealthText, _HealthBaseText, _playerHP);
        
    }

    //accessing an setting private variable _itemsCollected via public variable Items and get and set methods.
    public int Items
    {
        get { return _itemsCollected; }
        set
        {
            //update private var via the value keyword
            _itemsCollected = value;
            Debug.LogFormat("Horses collected: {0}", _itemsCollected);

            if ( _itemsCollected >= MaxItems )
             {
                //Add Win condition here
                // Time.timeScale = 0f; // freeze the game
                Progress.SetActive(true);
                ProgressText.text = "You found all the babies!! Return to Mama.";
                Teleport.horsesCollected = true;
                WinTube.SetActive(true);
                mamaText.text = "Thank you so much!!! I'd reward you for bringing my little infant horse babies home but I'm really poor so...";
                // if(OldHorse.activeBool == false)
                // {
                //     rewardHorse.SetActive(true);
                // }
                
                // WinButton.gameObject.SetActive(true);
             } else
             {
                //  ProgressText.text = "Horse found! Only " + (MaxItems - _itemsCollected) +" left to go!!!";
             }

                 UpdateText(ItemText, _ItemBaseText, Items);
             
           
        }

    }

    //function that will get triggered from a button to restart the Game
    public void RestartScene()
    {
        SceneManager.LoadScene(0); // reload scene index 0
        Time.timeScale = 1f; // resume normal time
    }


    //accessing an setting private variable _playerHP via public variable Health and get and set methods.
    public int Health
    {
        get { return _playerHP; }
        set
        {
            //update private var via the value keyword
            _playerHP = value;
           UpdateText(HealthText, _HealthBaseText, Health);
           Debug.LogFormat("Health: {0}", Health);
           
        }

    }


    //update the TextElements with baseText and new Value
    
    void UpdateText(TextMeshProUGUI whichText, string  baseText, int  value)
    {
        whichText.text = baseText + value;
    }
    
    
    /*
    public int HP
    {
        get { return _playerHP; }
        set
        {
            _playerHP = value;
            Debug.LogFormat("Lives: {0}", _playerHP);
        }

    }
    */
}

