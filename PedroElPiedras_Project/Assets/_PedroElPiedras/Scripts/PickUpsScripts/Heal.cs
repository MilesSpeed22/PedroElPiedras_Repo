using UnityEngine;

public class Heal : MonoBehaviour
{
    public GameObject healPickUp;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<Vidas>().Curar(1);
            healPickUp.SetActive(false);
        }
    }
}
