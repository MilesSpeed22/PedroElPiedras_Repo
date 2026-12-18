
using UnityEngine;

public class PruebaTotem : MonoBehaviour
{
    public GameObject orbeReferencia;
    public GameObject plataformaSalida;

    public GameObject Enemy;
    public GameObject Estrella;
    public GameObject Energia;

    private int enemigosMuertos = 0;
    private int enemigosActivos = 0;
    private int fase = 0;

    private bool activado = false;

    private bool faseTerminada = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !activado)
        {
            activado = true;

            orbeReferencia.SetActive(true);

            IniciarFase();
        }
    }

    private void IniciarFase()
    {
        enemigosMuertos = 0;
        faseTerminada = false;
        switch (fase)
        {
            case 0:
                InvocarEnemigos(2);
                //InvocarEnergia(10);
                break;

            case 1:
                InvocarEnemigos(2);
                //InvocarEnergia(10);
                break;

            case 2:
                InvocarEnemigos(2);
                //InvocarEnergia(10);
                break;

            case 3:
                Estrella.SetActive(true);
                plataformaSalida.SetActive(true);
                orbeReferencia.SetActive(false);
                Debug.Log("¡Todas las fases completadas!");
                break;
        }
    }

    private void InvocarEnemigos(int cantidad)
    {
        enemigosActivos = cantidad;

        for (int i = 0; i < cantidad; i++)
        {
            float z = Random.Range(632f, 675f);
            float x = Random.Range(654f, 697f);

            Instantiate(
                Enemy,
                new Vector3(x, 168f, z),
                Quaternion.identity
            );
        }
    }

    private void InvocarEnergia(int cantidad)
    {
        for (int i = 0; i < cantidad; i++)
        {
            float z = Random.Range(632f, 675f);
            float x = Random.Range(654f, 697f);

            Instantiate(
                Energia,
                new Vector3(x, 162f, z),
                Quaternion.identity
            );
        }
    }

    public void EnemigoMuerto()
    {
        if (faseTerminada)
            return;

        enemigosMuertos++;

        Debug.Log("Enemigos muertos: " + enemigosMuertos);
        Debug.Log("Fase actual: " + fase);

        if (enemigosMuertos >= enemigosActivos)
        {
            faseTerminada = true;
            fase++;

            Invoke(nameof(IniciarFase), 1f);
        }
    }
}