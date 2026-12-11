using UnityEngine;

public class RocaRompible : MonoBehaviour
{
    [SerializeField] private float vidas = 1f;
    public GameObject invocacionAlDestruir;

    void Update()
    {
        if (vidas <= 0)
        {
            invocacionAlDestruir.SetActive(true);
            Destroy(this.gameObject);
        }
    }

    public void Damage()
    {
        vidas--;
    }
}
