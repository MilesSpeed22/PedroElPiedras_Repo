using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine.VFX;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public PlayerInput playerInput;
    public AudioManager audioManager;
    public Rigidbody rb;
    private Animator animator;
    Vidas vidas;

    public float Energia;
    public TextMeshProUGUI textEnergia;
    public GameObject EnergiaUI;
    public GameObject EstrellasUI;
    public TextMeshProUGUI textEstrellas;
   

    public float Estrellas;
    //movimiento (si cambio la speed cambiar tambien la funcion del dashCC())
    public float speed = 15f;
    public float rotationSpeed = 10f;
    Vector2 moveInput;

    [SerializeField] private float acceleration = 32f;
    [SerializeField] private float deceleration = 70f;

    private Vector3 velocidadEmpuje;
    public float frenadoEmpuje = 15f;

    public bool puedeMoverse = true;
    //Salto
    [Header("Salto")]
    public float jumpHeight = 2f;
    public Transform groundCheck;
    private float groundCheckRadius = 0.3f;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] bool isGrounded;
    public bool doubleJump = false;
    private bool hasJumped;
    private float fallingTimer;
    public float fastFallDelay = 1f;
    public VisualEffect jumpVFX;

    //Dash
    [Header("Dash")]
    public float dashSpeed = 30f;
    public float timeDash;
    public bool canDash = true;
    public VisualEffect dashVFX;
    //Platform
    [Header("Plataforma")]
    public GameObject PlatformManager;
    public bool platformUnlock;
    

    //Piedra
    public GameObject piedra;
    private GameObject piedraInstanciada;
    public Transform piedraPos;
    public bool canPiedra = true;
    public int numPiedra;

    //Respawn
    [Header("Respawn")]
    public Transform[] respawn;
    public int respawnNum = 0;
    //private Vidas vidasScript;

    //Disparo
    [Header("Disparo")]
    public GameObject bullet;
    public Transform bulletPos;
    public GameObject bulletPossObject;
    public List<GameObject> enemies = new List<GameObject>();
    public GameObject enemyTarget;
    bool canDisparar = true;
    public bool disparoUnlock;
    private GameObject targetObject;
        

    //Tutoriales
    [Header("Tutoriales")]
    public GameObject[] tutoriales;
    public int tutoNum;

    [Header("Agarrarse a bordes")]
    [SerializeField] private LayerMask ledgeLayer;
    [SerializeField] private float wallCheckDistance = 0.8f;
    [SerializeField] private float chestHeight = 1.2f;
    [SerializeField] private float ledgeCheckDistance = 2f;
    [SerializeField] private float topProbeForward = 0.5f;
    [SerializeField] private float hangDrop = 1.4f;
    [SerializeField] private float hangOffset = 0.15f;
    [SerializeField] private CapsuleCollider playerCollider;
    public float ledgeGrabCooldown = 0.5f;
    private bool canGrabLedge = true;

    private bool isHanging;
    private bool isClimbing;

    private Vector3 hangPosition;
    private Vector3 climbPosition;
    private Vector3 ledgeNormal;

    public float ledgeJumpForce = 20f;

    [Header("Menu de Pausa")]
    public GameObject menuPausa;
    public GameObject barraVida;
    public GameObject bolasPoderes;

    [Header("Particulas")]
    public ParticleSystem landParticles;
    private bool wasGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        vidas = GetComponent<Vidas>();

    }

    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded && !wasGrounded)
        {
            landParticles.Play();
        }
        wasGrounded = isGrounded;

        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded)
        {
            doubleJump = false;
        }

        bool isFalling = !isGrounded && rb.linearVelocity.y < -0.1f && !hasJumped;

        if (isGrounded)
        {
            hasJumped = false;
        }

        if (isFalling)
        {
            fallingTimer += Time.deltaTime;
        }

        else
        {
            fallingTimer = 0f;
        }

        if (!isHanging && !isClimbing)
        {
            CheckForLedge();
        }

        if (isHanging)
        {
            animator.SetBool("isFalling", false);
            animator.SetBool("isFastFalling", false);

            if (moveInput.y < -0.5f) DropLedge();

            return;
        }

        if (isClimbing) return;

        bool isFastFalling = isFalling && fallingTimer >= fastFallDelay;

        animator.SetBool("isFalling", isFalling);
        animator.SetBool("isFastFalling", isFastFalling);
       
        UpdateJumpAnimations();

        Vector3 horizontalVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0f;
        animator.SetFloat("horizontalSpeed", horizontalVelocity.magnitude);

        Vector3 verticalSpeed = rb.linearVelocity;
        verticalSpeed.x = 0f;
        verticalSpeed.z = 0f;
    }
    private void FixedUpdate()
    {
        if (isHanging || isClimbing) return;
        Movimiento();       
        UpdateAnimations();
        
    }
    
  

    public void OnMove(InputAction.CallbackContext context)
    { 
        if (puedeMoverse && !isClimbing)
        {
            moveInput = context.ReadValue<Vector2>();
        }
        
    }
    
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (isHanging)
            {
                LedgeJump();
                return;
            }

            if (!isClimbing)
            {
                Jump();
                hasJumped = true;
            }
        }
    }
    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Dash();
        }
    }
    public void OnPlatform(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if(platformUnlock == true)
            {
                animator.SetBool("isInvoking", true);
                PlatformManager.GetComponent<PlatformManager>().InstPlatform();
                
            }
            
        }
    }
    public void OnCurarse(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            vidas.Curar(1);
        }
    }
    public void OnDisparo(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
           Disparo();
        }
    }
    public void OnMostrarUI(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            MostrarUI();
        }
    }

    private void Movimiento()
    {
        if (Camera.main == null) return;
        if (isHanging || isClimbing) return;
        if (vidas.isDying == true) return;
        
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDirection =
            camForward * moveInput.y +
            camRight * moveInput.x;

        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        // Velocidad horizontal actual
        Vector3 velocity = rb.linearVelocity;

        Vector3 currentHorizontalVelocity = new Vector3(velocity.x - velocidadEmpuje.x, 0f, velocity.z - velocidadEmpuje.z);

        // Velocidad horizontal deseada
        Vector3 targetVelocity = moveDirection * speed;

        // Aceleración al moverse y desaceleración al soltar el input
        float rate = moveDirection.sqrMagnitude > 0.01f ? acceleration : deceleration;

        Vector3 newHorizontalVelocity = Vector3.MoveTowards(currentHorizontalVelocity, targetVelocity, rate * Time.fixedDeltaTime);


        //reducir empuje progresivamente
        velocidadEmpuje = Vector3.MoveTowards(velocidadEmpuje, Vector3.zero, frenadoEmpuje * Time.fixedDeltaTime);

        //Sumar empujon al movimiento actual
        velocity.x = newHorizontalVelocity.x + velocidadEmpuje.x;
        velocity.z = newHorizontalVelocity.z + velocidadEmpuje.z;

        rb.linearVelocity = velocity;

        // Girar hacia donde se mueve el personaje
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
        }
    }
    private void Jump()
    {
        if (isGrounded || doubleJump)
        {
            rb.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
            animator.SetTrigger("isJumping");
            doubleJump = false;
            audioManager.PlaySFX(0);
            //jumpVFX.Play();
        }       
    }
    public void DoubleJump()
    {
        doubleJump = true;
    }

    public void Dash()
    {
        float horizontalSpeed = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z).magnitude;

        if (canDash && horizontalSpeed >= 0.1f)
        {
            animator.SetTrigger("isDashing");
            speed = dashSpeed;
            StartCoroutine(DashCC());
            canDash = false;
            StartCoroutine(CanDashCC());
            audioManager.PlaySFX(1);
            dashVFX.Play();
        }
        else return;
        
    }

    public void MoverseCorrutina()
    {
        StartCoroutine(MoverseCC());
    }
    IEnumerator MoverseCC()
    {
        yield return new WaitForSeconds(0.5f);
        puedeMoverse = true;
    }
    IEnumerator DashCC()
    {
        yield return new WaitForSeconds(0.3f);
        speed = 15f;
    }    
    IEnumerator CanDashCC()
    {
        yield return new WaitForSeconds(timeDash);
        canDash = true;
    }
    public void RecibirEmpuje(Vector3 fuerza)
    {
        velocidadEmpuje += fuerza;
        Debug.Log ("Empujon recibido: " + velocidadEmpuje);
    }

    public void Piedra()
    {
        
        
        if (canPiedra && numPiedra <= 1)
        {
            animator.SetTrigger("isInvoking");
            numPiedra++;
            piedraInstanciada = Instantiate(piedra, piedraPos.position, Quaternion.identity);
            canPiedra = false;
            StartCoroutine(CanPiedra());
           
        }
        if(numPiedra==2 && canPiedra)
        {
            numPiedra-=2;
            Destroy(piedraInstanciada);
        }
    }
    IEnumerator CanPiedra()
    {
        yield return new WaitForSeconds(1f);
        canPiedra = true;
    }
  

    public void Disparo()
    {
        if (disparoUnlock)
        {
            
            if (enemyTarget != null && canDisparar && Energia > 0)
            {
                Instantiate(bullet, bulletPos.position, Quaternion.identity);
                canDisparar = false;
                StartCoroutine(DisparoCC());
                EnergiaUIGestion();
                Energia--;
            }
        }
    
        
    }
    public void EnergiaUIGestion()
    {
        StartCoroutine(QuitarEnergiaUI());
    }

    public void MostrarUI()
    {
        EnergiaUIGestion();
        EstrellasUIGestion();
        vidas.BarraVidaUIGestion();
        
    }
    public IEnumerator QuitarEnergiaUI()
    {
        EnergiaUI.SetActive(true);
        textEnergia.text = Energia + "";
        yield return new WaitForSeconds(2f);
        EnergiaUI.SetActive(false);
    }
    public void EstrellasUIGestion()
    {
        StartCoroutine(QuitarEstrellasUI());
    }
    IEnumerator QuitarEstrellasUI()
    {
        EstrellasUI.SetActive(true);
        textEstrellas.text = Estrellas + "";
        yield return new WaitForSeconds(2f);
        EstrellasUI.SetActive(false);
    }

  
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("Rocks"))
        {
            enemies.Add(other.gameObject);
            ActualizarObjetivos();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("Rocks"))
        {
            enemies.Remove(other.gameObject);
            ActualizarObjetivos();
        }
        if (other.CompareTag("Dead"))
        {
            
            vidas = this.gameObject.GetComponent<Vidas>();
            vidas.FadeScreenGestion();
            vidas.ResetHealPickUp();
            transform.position = respawn[respawnNum].position;
            rb.linearVelocity = Vector3.zero;
            vidas.vida = vidas.maxVida;
            vidas.ActualizarBarraVida();
        }
    }
    public void ActualizarObjetivos()
    {
        if (enemies.Count == 0)
        {
            enemyTarget.GetComponent<TargetPlayer>().TargetDesactivate();
            enemyTarget = null;
            
            return;
        }
        
        float distanciaMasCorta = Mathf.Infinity;
        GameObject enemigoMasCercano = null;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null)
                continue;
            float distancia = Vector3.Distance(transform.position, enemy.transform.position);

            if (distancia < distanciaMasCorta)
            {
                distanciaMasCorta = distancia;
                enemigoMasCercano = enemy;
            }
        }
        if (enemyTarget)
        {
            enemyTarget.GetComponent<TargetPlayer>().TargetDesactivate();
        }
        enemyTarget = enemigoMasCercano;
        enemyTarget.GetComponent<TargetPlayer>().TargetActivate();
    }
    IEnumerator DisparoCC()
    {
        yield return new WaitForSeconds(1f);
        canDisparar = true;
    }

    //Animaciones

    private void UpdateAnimations()
    {
        if (isHanging || isClimbing)
        {
            animator.SetBool("isWalking", false);
            animator.SetBool("isRunning", false);
            return;
        }

        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        float currentSpeed = horizontalVelocity.magnitude;

        bool moving = moveInput.sqrMagnitude > 0.01f;

        animator.SetBool("isWalking", moving && currentSpeed < 12f);
        animator.SetBool("isRunning", moving && currentSpeed >= 12f);
    }

    //Agarrarse a bordes configuraciones

    private void CheckForLedge()
    {
        Debug.Log("Checkin for ledge");
        if (!canGrabLedge || isGrounded || isHanging || isClimbing) return;

        if (rb.linearVelocity.y > 0f) return;

        Vector3 wallOrigin = transform.position + Vector3.up * chestHeight;

        int rayCount = 24;

        for (int i = 0; i < rayCount; i++)
        {
            float angle = i * (360f / rayCount);

            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;

            if (Physics.Raycast(wallOrigin, direction, out RaycastHit wallHit, wallCheckDistance, ledgeLayer))
            {

                Debug.Log("wall detected");
                Vector3 topOrigin = wallHit.point - wallHit.normal * topProbeForward + Vector3.up * ledgeCheckDistance;

                if (Physics.Raycast(topOrigin, Vector3.down, out RaycastHit topHit, ledgeCheckDistance + 0.5f, ledgeLayer))
                {
                    Debug.Log("top detected");
                    if (topHit.point.y <= transform.position.y + 0.3f) continue;

                    if (Vector3.Angle(topHit.normal, Vector3.up) > 30f) continue;

                    float safeOffset = playerCollider.radius + 0.05f;

                    ledgeNormal = wallHit.normal;

                    hangPosition = topHit.point + wallHit.normal * safeOffset + Vector3.down * hangDrop;

                    climbPosition = topHit.point - wallHit.normal * 0.6f + Vector3.up * 0.1f;

                    Debug.Log("grabbin ledge");

                    GrabLedge();

                    return;
                }
                else Debug.Log("not detected");
            }
        }             
    }

    private void GrabLedge()
    {
        isHanging = true;

        moveInput = Vector2.zero;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.useGravity = false;
        rb.isKinematic = true;

        rb.position = hangPosition;

        transform.rotation = Quaternion.LookRotation(-ledgeNormal);

        animator.SetBool("isHanging", true);
    }

    private void DropLedge()
    {
        isHanging = false;

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.linearVelocity = Vector3.down * 2f;

        moveInput = Vector2.zero;

        animator.SetBool("isHanging", false);

        StartCoroutine(LedgeCooldown());
    }

    private void LedgeJump()
    {
        isHanging = false;

        rb.isKinematic = false;
        rb.useGravity = true;

        animator.SetBool("isHanging", false);
        animator.SetBool("isJumping", true);

        rb.linearVelocity = Vector3.up * ledgeJumpForce;

        hasJumped = true;
    }

    private IEnumerator LedgeCooldown()
    {
        canGrabLedge = false;

        yield return new WaitForSeconds(ledgeGrabCooldown);

        canGrabLedge = true;
    }

    private void UpdateJumpAnimations()
    {
        animator.SetFloat("verticalSpeed", rb.linearVelocity.y);
        animator.SetBool("isGrounded", isGrounded);
    }

    //Tutoriales

    public void OnCerrar(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            CerrarTutorial();
        }
    }

    public void Tutorial(int tutoNum)
    {
        tutoriales[tutoNum].SetActive(true);
        playerInput.SwitchCurrentActionMap("Tutorial");
    }

    public void CerrarTutorial()
    {
        playerInput.SwitchCurrentActionMap("Gameplay");
        tutoriales[tutoNum].SetActive(false);
    }

    //Menu Pausa
    
    public void OnPausa(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Pausa();
        }
    }

    public void OnCerrarMenu(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            CerrarMenu();
        }
    }
    public void Pausa()
    {
        playerInput.SwitchCurrentActionMap("Menu");
        menuPausa.SetActive(true);
        barraVida.SetActive(false);
        bolasPoderes.SetActive(false);
        Time.timeScale = 0f;
        menuPausa.GetComponent<SeleccionarPrimerBoton>().SeleccionarBoton();
    }

    public void CerrarMenu()
    {
        playerInput.SwitchCurrentActionMap("Gameplay");
        menuPausa.SetActive(false);
        Time.timeScale = 1f;

    }

    private void OnDrawGizmos()
    {
        Vector3 wallOrigin = transform.position + Vector3.up * chestHeight;
        Gizmos.color = Color.red;
        Gizmos.DrawRay(wallOrigin,transform.forward * wallCheckDistance);
    }

}
