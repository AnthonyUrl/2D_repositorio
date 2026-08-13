using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat system")]
    [SerializeField] float damage = 20;
    [SerializeField] float attackRadius = 0.5f;
    [SerializeField] Transform attackPoint;
    [SerializeField] LayerMask isDamageable;

    [Header("Air Attack")]
    [SerializeField] bool canAttackInAir = true;
    [SerializeField] bool reduceFallOnAirAttack = true;
    [SerializeField] [Range(0f, 1f)] float airAttackGravityMultiplier = 0.3f;

    private PlayerAnimation playerAnimation;
    private VisualDamageFeedback damageFeedback;
    private HealthSystem healthSystem;
    private PlayerMovement playerMovement;
    private Rigidbody2D rb;

    private float initialGravityScale;
    private bool isAirAttacking = false;

    private bool canAttack = true;

    public bool CanAttack { get => canAttack; set => canAttack = value; }

    private void Awake()
    {
        playerAnimation = GetComponentInChildren<PlayerAnimation>();
        damageFeedback = GetComponentInChildren<VisualDamageFeedback>();
        healthSystem = GetComponent<HealthSystem>();
        playerMovement = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody2D>();
        initialGravityScale = rb.gravityScale;
    }

    private void Start()
    {
        UIManager.Instance.HealthBar.SetMaxHealth(healthSystem.MaxHealth);
    }

    private void Update()
    {
        HandleAirAttackGravityReset();

        if(!canAttack) return;

        if(!canAttackInAir && !playerMovement.IsGrounded()) return;

        if(Input.GetMouseButtonDown(0))
        {
            TriggerAttack();
        }

        // Testing
        //if(Input.GetMouseButtonDown(1))
        //{
        //    healthSystem.TakeDamage(10);
        //}
    }

    private void HandleAirAttackGravityReset()
    {
        if(isAirAttacking && playerMovement.IsGrounded())
        {
            EndAirAttackGravity();
        }
    }

    private void TriggerAttack()
    {
        if(!playerMovement.IsGrounded() && reduceFallOnAirAttack)
        {
            StartAirAttackGravity();
        }

        playerAnimation.TriggerAttack();
    }

    private void StartAirAttackGravity()
    {
        isAirAttacking = true;
        rb.gravityScale = initialGravityScale * airAttackGravityMultiplier;
    }

    public void EndAirAttackGravity()
    {
        isAirAttacking = false;
        rb.gravityScale = initialGravityScale;
    }

    // Se ejecuta desde un evento de animacion
    public void Attack()
    {
        EndAirAttackGravity();

        Collider2D[] colliders = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, isDamageable);
        foreach(Collider2D collider in colliders)
        {
            HealthSystem enemyHealth = collider.GetComponent<HealthSystem>();

            if(enemyHealth == null)
            {
                Debug.LogWarning($"HealthSystem not found in {collider.name}");
                continue;
            }

            enemyHealth.TakeDamage(damage);

            var enemy = collider.GetComponent<EnemyBase>();
            if(enemy != null && !enemy.IsOnEnemyDeathSubscribed)
            {
                enemy.OnEnemyDeath += HandleEnemyDeath;
                enemy.IsOnEnemyDeathSubscribed = true;
            }
        }
    }

    private void HandleEnemyDeath(EnemyBase enemy)
    {
        GameManager.Instance.IncreaseScore(enemy.ScoreValue);
        enemy.OnEnemyDeath -= HandleEnemyDeath;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(attackPoint.position, attackRadius);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Si mi ataque atraviesa a un enemigo
        if(collision.CompareTag(Constants.TAGS.ENEMY))
        {
            collision.GetComponent<HealthSystem>()?.TakeDamage(damage);
        }
    }

    private void TriggerVisualFeedback(float dmg)
    {
        damageFeedback.TriggerFeedback();
        CameraShakeManager.Instance.TriggerShake();
    }

    private void OnDamageTaken(float damage)
    {
        TriggerVisualFeedback(damage);
        UIManager.Instance.HealthBar.SetHealth(healthSystem.CurrentHealth);
    }

    private void OnEnable()
    {
        healthSystem.OnDamage += OnDamageTaken;
        healthSystem.OnDeath += HandleDeath;
    }

    private void OnDestroy()
    {
        healthSystem.OnDamage -= OnDamageTaken;
        healthSystem.OnDeath -= HandleDeath;
    }

    private void HandleDeath(HealthSystem playerHealth)
    {
        UIManager.Instance.ShowDeathScreen();
    }
    
}
