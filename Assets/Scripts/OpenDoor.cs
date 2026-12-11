using UnityEngine;

public class OpenDoor : MonoBehaviour
{
    
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Player")
        {
            Destroy(this.transform.gameObject);
        }
        
    }

}
