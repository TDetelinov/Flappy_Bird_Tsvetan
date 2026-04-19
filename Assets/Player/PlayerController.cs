using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para reiniciar la escena

public class PlayerController : MonoBehaviour
{
    [Header("Físicas y Salto")]
    public float jumpForce = 5f;
    private Rigidbody2D rb;

    [Header("Inclinación (Rotación)")]
    public float tiltAmount = 25f; // Ángulo máximo hacia arriba/abajo
    public float tiltSpeed = 5f;    // Qué tan rápido rota
    
    [Header("Límites de Pantalla")]
    public float upperLimit = 5.0f; // Ajusta según tu cámara
    public float lowerLimit = -5.0f;

    [Header("Animación")]
    private Animator animator;
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip wingSound;
    public AudioClip hitSound;

    // Estado del juego para evitar saltos si hemos chocado
    private bool isDead = false;
    
    private bool hasStarted = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.simulated = false; // El pájaro no cau fins que comencem
        animator = GetComponent<Animator>();
        Time.timeScale = 1f;

        // Empezamos en estado Idle (por defecto en el Animator)
        // Pero por si acaso, forzamos un reset si fuera necesario en el futuro
        // animator.SetTrigger("OnPause"); 
    }

    void Update()
    {
        if (isDead) return;
        
        // Comprovar si volem començar (Tap o tecla X)
        if (!hasStarted)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.X))
            {
                StartGame();
            }
            return; 
        }

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.X))
        {
            Jump();
        }
    
        ApplyTilt();

        // --- DETECTAR LÍMITES DE PANTALLA ---
        if (transform.position.y > upperLimit || transform.position.y < lowerLimit)
        {
            HandleHit();
        }
    }

    void StartGame()
    {
        hasStarted = true;
        rb.simulated = true;
        Jump();
        // Aquí podríem avisar al PipeSpawner que comenci a crear tubs
    }
    
    void Jump()
    {
        // Resetear velocidad vertical para salto consistente
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0); 
        rb.linearVelocity += Vector2.up * jumpForce;
        
        PlaySound(wingSound);

        // Disparar la animación de Fly
        animator.SetTrigger("OnFly");
    }
    
    public void PlaySound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    void ApplyTilt()
    {
        // Calculamos el ángulo objetivo basado en la velocidad vertical (rb.velocity.y)
        // Si sube, inclina arriba (+); si baja, inclina abajo (-)
        float targetAngle = Mathf.Clamp(rb.linearVelocity.y * tiltAmount, -tiltAmount, tiltAmount);

        // Creamos la rotación objetivo en el eje Z
        Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);

        // Suavizamos la rotación actual hacia la rotación objetivo
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, tiltSpeed * Time.deltaTime);
    }

    // --- DETECTAR PASO POR TUBERÍA (Trigger) Y CHOQUES ---
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Si el trigger del tubo tiene un Tag llamado "Score", sumamos puntos
        if (other.CompareTag("Score") && !isDead)
        {
            GameManager.Instance.IncreaseScore();
        }
    }
    
    // --- DETECTAR COLISIONES (PARA ANIMACIÓN HIT) ---

    private void OnCollisionEnter2D(Collision2D collision) 
    {
        // Si chocamos con cualquier cosa (tubos, suelo) y no estamos muertos ya
        if (!isDead)
        {
            HandleHit();
        }
        
        PlaySound(hitSound);
    }
    

    void HandleHit()
    {
        if (isDead) return;

        isDead = true;
        animator.SetTrigger("OnHit");

        // Llamamos al GameManager para que muestre la pantalla y pause
        GameManager.Instance.ShowGameOver(); 
    }
    
    public void RestartGame()
    {
        // Cargamos la escena actual de nuevo para reiniciar
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Método para resetear al pájaro (para usar desde un menú de reinicio)
    public void ResetPlayer()
    {
        isDead = false;
        transform.position = Vector3.zero; // O tu posición inicial
        transform.rotation = Quaternion.identity;
        rb.linearVelocity = Vector2.zero;
        animator.SetTrigger("OnPause"); // Volver a Idle/Pause
    }
}