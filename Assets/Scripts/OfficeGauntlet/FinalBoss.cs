using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(Rigidbody))]
public class FinalBoss : MonoBehaviour
{
    public Transform player;
    public Transform model;
    public float moveSpeed = 2.6f;
    public float turnSpeed = 360f;
    [Tooltip("Distance from the boss collider at which it stops and attacks.")]
    public float stopDistance = .6f;
    public int damage = 1;
    public float attackCooldown = 1f;

    private Rigidbody body;
    private Collider bodyCollider;
    private Collider playerCollider;
    private PlayerController playerController;
    private OfficePlayerVitals playerHealth;
    private EnemyHealth bossHealth;
    private Vector3 startPosition;
    private int startHealth;
    private float nextAttack;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        bodyCollider = GetComponents<Collider>()[0];
        bossHealth = GetComponent<EnemyHealth>();
        startHealth = bossHealth ? bossHealth.health : 1;
        startPosition = transform.position;
        body.isKinematic = false;
        body.constraints = RigidbodyConstraints.FreezeRotation;
    }
    private void Start() { FindPlayer(); }
    private void FindPlayer()
    {
        if (!player && PlayerController.instance) player = PlayerController.instance.transform;
        if (!player) return;
        playerController = player.GetComponent<PlayerController>();
        playerHealth = player.GetComponent<OfficePlayerVitals>();
        playerCollider = player.GetComponent<Collider>();
    }
    private bool CanAct => player && playerController && playerController.IsControlEnabled &&
        Time.timeScale > 0f && (!bossHealth || bossHealth.health > 0);
    private float PlayerDistance()
    {
        Vector3 target = playerCollider ? playerCollider.bounds.center : player.position;
        Vector3 closest = bodyCollider.ClosestPoint(target);
        Vector3 playerPoint = playerCollider ? playerCollider.ClosestPoint(closest) : target;
        return Vector3.Distance(closest, playerPoint);
    }
    private void FixedUpdate()
    {
        if (!player) FindPlayer();
        Vector3 velocity = Vector3.zero;
        if (CanAct)
        {
            Vector3 direction = player.position - bodyCollider.bounds.center;
            direction.y = 0f;
            if (direction.sqrMagnitude > .001f)
            {
                if (PlayerDistance() > stopDistance) velocity = direction.normalized * moveSpeed;
                if (model) model.rotation = Quaternion.RotateTowards(model.rotation,
                    Quaternion.LookRotation(direction), turnSpeed * Time.fixedDeltaTime);
            }
        }
        body.linearVelocity = new Vector3(velocity.x, body.linearVelocity.y, velocity.z);
    }
    private void Update()
    {
        if (!CanAct || !playerHealth || Time.time < nextAttack || PlayerDistance() > stopDistance + .05f) return;
        // Don't reach through a wall between the boss and the player.
        Vector3 origin = bodyCollider.bounds.center;
        Vector3 target = playerCollider ? playerCollider.bounds.center : player.position;
        Vector3 line = target - origin;
        foreach (var hit in Physics.RaycastAll(origin, line.normalized, line.magnitude,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            if (!hit.transform.IsChildOf(transform) && !hit.transform.IsChildOf(player)) return;
        if (!playerHealth.TakeDamage(damage)) return;
        nextAttack = Time.time + attackCooldown;
        if (playerHealth.Health == 0 && !playerHealth.director)
        {
            playerController.Respawn();
            playerHealth.Restore();
            body.position = startPosition;
            body.linearVelocity = Vector3.zero;
            if (bossHealth) bossHealth.health = startHealth;
        }
    }
}
