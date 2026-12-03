using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(EnemyHealth))]
public class ComputerMeleeBoss : MonoBehaviour
{
    public ComputerBossFight fight;
    public Transform facingRoot;
    public Animator animator;
    [Min(1)] public int maxHealth = 60;
    public float moveSpeed = 2.6f;
    public float turnSpeed = 240f;
    public float attackRange = 3.6f;
    public float hitRange = 3.9f;
    public float windUp = .6f;
    public float attackDuration = 1.5f;
    public float attackCooldown = .4f;
    public Vector2 arenaMin;
    public Vector2 arenaMax;
    public bool IsAttacking { get; private set; }
    public int AttackCount { get; private set; }
    public int SuccessfulHits { get; private set; }
    private Rigidbody body;
    private EnemyHealth health;
    private float nextAttack;
    private void Awake() { body = GetComponent<Rigidbody>(); health = GetComponent<EnemyHealth>(); }
    public void ResetAt(Vector3 position)
    {
        StopAllCoroutines(); IsAttacking = false;
        health.health = maxHealth; body.position = position; transform.position = position;
        body.linearVelocity = Vector3.zero; nextAttack = Time.time + 1f;
        if (animator) { animator.Rebind(); animator.Update(0); animator.SetBool("Moving", false); }
    }
    private bool CanAct => fight && fight.IsCombatActive && fight.player && fight.player.IsControlEnabled && health.health > 0;
    private void StopMoving()
    {
        body.linearVelocity = new Vector3(0, body.linearVelocity.y, 0);
        if (animator) animator.SetBool("Moving", false);
    }
    private void FixedUpdate()
    {
        if (!CanAct || IsAttacking) { StopMoving(); return; }
        Vector3 delta = fight.player.transform.position - body.position; delta.y = 0;
        if (delta.sqrMagnitude < .001f) { StopMoving(); return; }
        if (facingRoot) facingRoot.rotation = Quaternion.RotateTowards(facingRoot.rotation, Quaternion.LookRotation(delta), turnSpeed * Time.fixedDeltaTime);
        if (delta.magnitude <= attackRange) { StopMoving(); return; }
        Vector3 velocity = delta.normalized * moveSpeed;
        Vector3 next = body.position + velocity * Time.fixedDeltaTime;
        if (next.x < arenaMin.x || next.x > arenaMax.x) velocity.x = 0;
        if (next.z < arenaMin.y || next.z > arenaMax.y) velocity.z = 0;
        body.linearVelocity = new Vector3(velocity.x, body.linearVelocity.y, velocity.z);
        if (animator) animator.SetBool("Moving", velocity.sqrMagnitude > .01f);
    }
    private void Update()
    {
        if (!CanAct || IsAttacking || Time.time < nextAttack) return;
        Vector3 delta = fight.player.transform.position - transform.position; delta.y = 0;
        if (delta.magnitude > attackRange) return;
        if (facingRoot && delta.sqrMagnitude > .001f) facingRoot.rotation = Quaternion.LookRotation(delta);
        StartCoroutine(Swing());
    }
    private IEnumerator Swing()
    {
        IsAttacking = true; AttackCount++; StopMoving();
        if (animator) animator.SetTrigger("Attack");
        yield return new WaitForSeconds(windUp);
        if (CanAct)
        {
            Vector3 delta = fight.player.transform.position - transform.position;
            float height = Mathf.Abs(delta.y); delta.y = 0;
            Vector3 forward = facingRoot ? facingRoot.forward : transform.forward;
            if (delta.magnitude <= hitRange && height < 2.8f && Vector3.Dot(forward, delta.normalized) > .2f)
                if (fight.vitals.TakeDamage(1)) SuccessfulHits++;
        }
        yield return new WaitForSeconds(Mathf.Max(.01f, attackDuration - windUp));
        IsAttacking = false; nextAttack = Time.time + attackCooldown;
    }
}
