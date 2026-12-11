using UnityEngine;
using TMPro;

public class HorseSpeak : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    [SerializeField] GameObject mamaSpeak;
    [SerializeField] TextMeshProUGUI mamaSaying;
    public GameObject babies;
    public GameBehaviour GameManager;
    
    private void Start()
    {
        GameManager = GameObject.Find("GameManager").GetComponent<GameBehaviour>();
        babies.SetActive(false);
    }

    // Update is called once per frame
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager._itemsCollected == 5){
                mamaSaying.text = "Thank you so much!!! I'd reward you for bringing my little infant horse babies home but I'm really poor so...";
            }
            mamaSpeak.SetActive(true);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            mamaSpeak.SetActive(false);
        }
    }

    public void Update()
    {
        if (GameManager._itemsCollected == 5){
            babies.SetActive(true);
        }
    }
}
