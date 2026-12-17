using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyGroundAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public Animator anim;
    Rigidbody rb;
    private Transform player;
    private bool follow = false;
    private bool attack = false;
    Vidas vidas;
 


    public GameObject attackCol;

    public Transform spawnEnemy;

    public GameObject target2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (follow)
        {
            if (!attack)
            {
                
                agent.SetDestination(player.position);
                StartCoroutine(ColCC());
            }
            else
            {
                agent.SetDestination(target2.transform.position);
                //attackCol.SetActive(true);
            }
            
            anim.SetBool("Walk", true);
          
        }
        else 
        {
            agent.SetDestination(spawnEnemy.position);
        }

        
    }
 
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            follow = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            follow = false;
            agent.ResetPath();
           
            rb.linearVelocity = Vector3.zero;
        }
    }

    public void Attack()
    { 
        attack = true;
        agent.speed = 70f;
        attackCol.SetActive(true);
    }

    public void ResetAttack()
    {
        attack = false;
        agent.speed = 8f;
        agent.ResetPath();

    }

    public void Walk()
    {
        
        StartCoroutine(CanAttackCC());
        
    }
    IEnumerator CanAttackCC()
    {
        yield return new WaitForSeconds(2f);
        anim.SetBool("Walk", false);
        anim.SetTrigger("Attack");
    }

   IEnumerator ColCC()
    {
        yield return new WaitForSeconds(0.5f);
        attackCol.SetActive(false);
    }
}
