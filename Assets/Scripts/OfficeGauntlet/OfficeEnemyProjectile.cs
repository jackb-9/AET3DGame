using UnityEngine;

public class OfficeEnemyProjectile : MonoBehaviour
{
    private Vector3 direction;
    private float speed;
    private Transform owner;
    public void Launch(Vector3 heading,float velocity,Transform source)
    { direction=heading.normalized;speed=velocity;owner=source;Destroy(gameObject,5f); }
    private bool Ignore(Collider collider)
    { return collider.transform.IsChildOf(owner) || collider.GetComponentInParent<OfficeEnemy>(); }
    private void FixedUpdate()
    {
        if(!owner) {Destroy(gameObject);return;}
        float distance=speed*Time.fixedDeltaTime;
        Collider target=null;
        float nearest=float.PositiveInfinity;
        foreach(Collider overlap in Physics.OverlapSphere(transform.position,0.12f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
            if(!Ignore(overlap)) {target=overlap;nearest=0;break;}
        foreach(RaycastHit hit in Physics.SphereCastAll(transform.position,0.12f,direction,distance,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
            if(!Ignore(hit.collider) && hit.distance<nearest) {target=hit.collider;nearest=hit.distance;}
        if(target)
        {
            OfficePlayerVitals vitals=target.GetComponentInParent<OfficePlayerVitals>();
            if(vitals) vitals.TakeDamage(1);
            Destroy(gameObject);
            return;
        }
        transform.position+=direction*distance;
    }
}
