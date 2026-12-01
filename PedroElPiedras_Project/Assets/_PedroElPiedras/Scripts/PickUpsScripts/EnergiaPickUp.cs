using TMPro;
using UnityEngine;

public class EnergiaPickUp : MonoBehaviour
{
   

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>().Energia++;
            Destroy(gameObject);
        }
    }
}
