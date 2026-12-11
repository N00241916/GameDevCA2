using UnityEngine;

public class OldHorse : MonoBehaviour
{
    public static bool activeBool = true;

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.name == "Player")
        {
            activeBool = false;
            this.transform.gameObject.SetActive(false);
        }
        
    }

}
