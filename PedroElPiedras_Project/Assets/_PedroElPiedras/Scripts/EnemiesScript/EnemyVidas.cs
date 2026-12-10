using UnityEngine;

public class EnemyVidas : MonoBehaviour
{
    [SerializeField] private float vidas = 3f;
    
    void Update()
    {
        if (vidas <= 0)
        {
            Destroy(this.gameObject);
        }
    }

    public void Damage()
    {
        vidas--;
    }
    
}
