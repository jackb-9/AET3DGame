using UnityEngine;

public class OfficeEnemy : MonoBehaviour
{
    public float moveSpeed = 2.6f;
    public bool firesProjectiles;
    public float fireInterval = 2.5f;
    public float projectileSpeed = 8f;
    public OfficeEnemyProjectile projectilePrefab;
    public OfficeEncounter arena;
    public LineRenderer warningLine;
    private Rigidbody body;
    private PlayerController player;
    private float nextShot;
    private bool aiming;
    private Vector3 shotTarget;
    private readonly float[] angles = {0,30,-30,60,-60,90,-90,120,-120};
    private void Start()
    {
        body=GetComponent<Rigidbody>();
        player=PlayerController.instance;
        nextShot=Time.time+1.5f+Random.value*0.8f;
        if(warningLine) warningLine.enabled=false;
    }
    private void FixedUpdate()
    {
        if(!player || !player.IsControlEnabled || !arena || !arena.IsActive)
        { if(body) body.linearVelocity=new Vector3(0,body.linearVelocity.y,0); return; }
        Vector3 delta=player.transform.position-transform.position;
        delta.y=0;
        Vector3 desired=delta.sqrMagnitude>0.01f ? delta.normalized : Vector3.zero;
        Vector3 heading=Vector3.zero;
        if(moveSpeed>0f && delta.magnitude>1.05f)
        {
            foreach(float angle in angles)
            {
                Vector3 candidate=Quaternion.Euler(0,angle,0)*desired;
                Vector3 next=body.position+candidate;
                if(Mathf.Abs(next.x-arena.arenaCenter.x)>arena.arenaHalfSize.x || Mathf.Abs(next.z-arena.arenaCenter.z)>arena.arenaHalfSize.y) continue;
                bool blocked=false;
                foreach(RaycastHit hit in Physics.SphereCastAll(body.position+Vector3.up*0.1f,0.33f,candidate,0.9f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                {
                    if(hit.transform.IsChildOf(transform) || hit.collider.GetComponentInParent<PlayerController>() || hit.collider.GetComponentInParent<OfficeEnemy>()) continue;
                    if(Vector3.Dot(hit.normal,candidate)<-0.01f) {blocked=true;break;}
                }
                if(!blocked) {heading=candidate;break;}
            }
        }
        body.linearVelocity=new Vector3(heading.x*moveSpeed,body.linearVelocity.y,heading.z*moveSpeed);
        if(desired.sqrMagnitude>0.01f) body.MoveRotation(Quaternion.LookRotation(desired));
    }
    private void Update()
    {
        if(!firesProjectiles || !player || !arena || !arena.IsActive || !player.IsControlEnabled || Time.timeScale<=0) return;
        if(!aiming && Time.time>=nextShot)
        {
            aiming=true;
            shotTarget=player.transform.position;
            shotTarget.y=transform.position.y;
            if(warningLine) warningLine.enabled=true;
        }
        if(aiming)
        {
            if(warningLine) {warningLine.SetPosition(0,transform.position);warningLine.SetPosition(1,shotTarget);}
            if(Time.time<nextShot+0.4f) return;
            Vector3 direction=shotTarget-transform.position;
            direction.y=0;
            if(direction.sqrMagnitude>0.01f && projectilePrefab)
            {
                Vector3 spawn=transform.position+direction.normalized*0.8f;
                OfficeEnemyProjectile bullet=Instantiate(projectilePrefab,spawn,Quaternion.LookRotation(direction));
                bullet.Launch(direction.normalized,projectileSpeed,transform);
            }
            aiming=false;
            if(warningLine) warningLine.enabled=false;
            nextShot=Time.time+fireInterval;
        }
    }
    private void OnCollisionStay(Collision collision)
    {
        if(!arena || !arena.IsActive) return;
        OfficePlayerVitals vitals=collision.collider.GetComponentInParent<OfficePlayerVitals>();
        if(vitals) vitals.TakeDamage(1);
    }
}
