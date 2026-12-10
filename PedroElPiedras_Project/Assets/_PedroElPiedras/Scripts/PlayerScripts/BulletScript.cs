using UnityEngine;

public class BulletScript : MonoBehaviour
{
    GameObject player;
    PlayerController playerController;

    public float speed = 20f;

    GameObject enemyTarget;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        playerController = player.GetComponent<PlayerController>();
        enemyTarget = playerController.enemyTarget;
    }

    // Update is called once per frame
    void Update()
    {
        if(!enemyTarget)
        {
            Destroy(gameObject);
            
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, enemyTarget.transform.position, speed * Time.deltaTime);
        }
        
    }


    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.gameObject.tag);

        if (collision.gameObject.CompareTag("Player")) return;

        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<EnemyVidas>().Damage();
        }
        if (collision.gameObject.CompareTag("Rocks"))
        {
            collision.gameObject.GetComponent<RocaRompible>().Damage();
        }

        if (collision.gameObject.CompareTag("Shield"))
        {
            Debug.Log("shield");
        }
        Destroy(gameObject);
    }
}
