using UnityEngine;

public class TutorialTotem : MonoBehaviour
{
    [SerializeField] int numTuto;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>().Tutorial(numTuto);
        }
    }



}
