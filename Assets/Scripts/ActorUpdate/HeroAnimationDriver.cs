using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(300)]
public class HeroAnimationDriver : MonoBehaviour
{
    public Animator animator;
    public AnimationClip dashClip;
    private PlayerController player;
    private IsometricMouseCombat combat;
    private Rigidbody body;
    private int lastShotCount;
    private void Awake()
    {
        player=GetComponent<PlayerController>();
        combat=GetComponent<IsometricMouseCombat>();
        body=GetComponent<Rigidbody>();
    }
    private void LateUpdate()
    {
        if(!animator || !player || !body) return;
        Vector3 velocity=body.linearVelocity;velocity.y=0;
        float speed=velocity.magnitude;
        animator.SetFloat("Speed",speed);
        animator.SetFloat("MovePlayback",speed>.1f ? Mathf.Clamp(speed/5f,.8f,2f) : 1f);
        animator.SetBool("Grounded",player.IsGrounded);
        animator.SetBool("IsDashing",player.IsDashing);
        animator.SetFloat("DashPlayback",dashClip ? dashClip.length/Mathf.Max(.02f,player.dashDuration) : 1f);
        if(combat && combat.ShotsFired!=lastShotCount)
        {
            lastShotCount=combat.ShotsFired;
            animator.SetTrigger("Shoot");
        }
        if(animator.layerCount>1)animator.SetLayerWeight(1,player.IsDashing?0f:1f);
    }
}
