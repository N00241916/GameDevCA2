using UnityEngine;

public class OldSpeak : MonoBehaviour
{
    public GameObject oldText;

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.name == "Player")
        {
            if(OldHorse.activeBool == true)
            {
                oldText.SetActive(true);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if(other.gameObject.name == "Player")
        {
            oldText.SetActive(false);
        }
    }
}
