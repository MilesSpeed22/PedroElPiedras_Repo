using UnityEngine;

public class RocaRompible : MonoBehaviour
{
    [SerializeField] public float vidas = 1f;
    public GameObject invocacionAlDestruir;
    public bool lleno;
    void Update()
    {
        if (vidas <= 0)
        {
            if (lleno)
            {
                invocacionAlDestruir.SetActive(true);
            }
            Destroy(this.gameObject);
        }
    }

    public void Damage()
    {
        vidas--;
    }
}
