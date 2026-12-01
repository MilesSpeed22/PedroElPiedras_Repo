using UnityEngine;

public class Heal : MonoBehaviour
{
    public GameObject healPickUp;
 
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<Vidas>().Curar(1);
            healPickUp.SetActive(false);
        }
    }

    
}
