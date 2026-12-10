using UnityEngine;

public class DisparoUnlock : MonoBehaviour
{
    public Transform lockSpawn; 
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.GetComponent<PlayerController>().Estrellas >= 16)
            {
                other.GetComponent<PlayerController>().disparoUnlock = true;
                other.GetComponent<PlayerController>().bulletPossObject.SetActive(true);
                Destroy(gameObject);
            }
            else
            {
                other.transform.position = lockSpawn.position;
            }
        }
    }
}
