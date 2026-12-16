using TMPro;
using UnityEngine;

public class EnergiaPickUp : MonoBehaviour
{
   

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>().Energia++;
            other.GetComponent<PlayerController>().EnergiaUIGestion();
            other.GetComponent<PlayerController>().textEnergia.text = other.GetComponent<PlayerController>().Energia + "";
            Destroy(gameObject);
        }
    }
}
