using UnityEngine;

public class EnemyPruebaTotem : MonoBehaviour
{
    public PruebaTotem pruebaTotem;
    public GameObject totemPrueba;
    public EnemyVidas enemyVidas;
    public EnemyGroundAI enemyIA;
    public GameObject Player;

    public bool muerto = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        totemPrueba = GameObject.FindGameObjectWithTag("TotemPrueba");
        Player = GameObject.FindGameObjectWithTag("Player");
        pruebaTotem = totemPrueba.GetComponent<PruebaTotem>();
        enemyIA.spawnEnemy = totemPrueba.transform;
        enemyVidas.playerController = Player.GetComponent<PlayerController>();
        
    }

    // Update is called once per frame
   
      private void Update()
    {
        if (enemyVidas.vidas <= 0 && !muerto)
        {
            muerto = true;

            pruebaTotem.EnemigoMuerto();

            Destroy(gameObject);
        }
    }
}

    

