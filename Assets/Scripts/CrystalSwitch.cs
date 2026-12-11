using UnityEngine;
using System;
using System.Collections;

public class CrystalSwitch : MonoBehaviour
{
    
    public GameObject hiddenWall;
    public GameObject mystText;
    public GameBehaviour GameManager;

    void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.name == "Spinner(Clone)")

            hiddenWall.SetActive(false);
            GameManager.StartCoroutine(textTime(5f));
            Destroy(this.transform.gameObject);

    }

    public IEnumerator textTime(float timetime)
    {
        mystText.SetActive(true);
        yield return new WaitForSeconds(timetime);
        mystText.SetActive(false);
    }

}
