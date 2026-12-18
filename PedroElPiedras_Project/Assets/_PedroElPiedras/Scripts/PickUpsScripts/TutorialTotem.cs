using UnityEngine;

public class TutorialTotem : MonoBehaviour
{
    [SerializeField] int numTuto;
    public bool yaActivado;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (!yaActivado && other.GetComponent<PlayerController>().platformUnlock)
            {
                other.GetComponent<PlayerController>().Tutorial(numTuto);
                yaActivado = true;
            }
        }
    }



}
