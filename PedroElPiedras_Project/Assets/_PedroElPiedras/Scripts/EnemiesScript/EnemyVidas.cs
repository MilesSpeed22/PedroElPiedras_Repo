using UnityEngine;

public class EnemyVidas : MonoBehaviour
{
    [SerializeField] private float vidas = 3f;
    public GameObject targetPlayer;
    public PlayerController playerController;
    void Update()
    {
        if (vidas <= 0)
        {
            playerController.ActualizarObjetivos();
            Destroy(this.gameObject);
        }
    }

    public void Damage()
    {
        vidas--;
    }
    public void TargetActivate()
    {
        targetPlayer.SetActive(true);
    }
    public void TargetDesactivate()
    {
        targetPlayer.SetActive(false);
    }
}
