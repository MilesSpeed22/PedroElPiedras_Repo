using UnityEngine;

public class EnemyVidas : MonoBehaviour
{
    [SerializeField] private float vidas = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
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
