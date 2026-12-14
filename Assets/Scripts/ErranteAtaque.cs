
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class WeirdCreatureAI : MonoBehaviour
{
    [Header("Referencias")]
    public Transform player;
    public NavMeshAgent agent;
    public Animator animator;

    [Header("Deteccion del jugador")]
    public float detectionRange = 35f;
    public float attackRange = 1.8f;

    [Header("Persecucion")]
    public float movementSpeed = 8f;
    public float normalSpeed = 4.5f;

    [Header("Ataque")]
    public float attackCooldown = 1f;

    private bool playerDetected = false;
    private bool gameOver = false;
    private float nextAttackTime;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (agent != null)
        {
            agent.speed = normalSpeed;
            agent.stoppingDistance = attackRange;
        }
    }

    void Update()
    {
        if (player == null || agent == null || gameOver)
            return;

        if (!agent.isOnNavMesh)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // Detectar al jugador
        if (!playerDetected && distance <= detectionRange)
        {
            playerDetected = true;
            agent.speed = movementSpeed;
        }

        // Perseguir al jugador
        if (playerDetected)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);

            // Comprobar si el monstruo alcanzó al jugador
            if (distance <= attackRange)
            {
                AttackPlayer();
            }
        }

        // Animaciones, si existe un Animator Controller
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            bool moving = playerDetected &&
                          agent.velocity.sqrMagnitude > 0.1f;

            animator.SetBool("IsMoving", moving);
        }
    }

    void AttackPlayer()
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        GameOver();
    }

    void GameOver()
    {
        gameOver = true;

        agent.isStopped = true;

        if (animator != null)
        {
            animator.SetBool("IsMoving", false);
        }

        // Detener el tiempo del juego
        Time.timeScale = 0f;

        Debug.Log("GAME OVER: El monstruo atrapó al jugador.");
    }
}
