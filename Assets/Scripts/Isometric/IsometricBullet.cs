using UnityEngine;

public class IsometricBullet : MonoBehaviour
{
    private Vector3 direction;
    private float speed;
    private float remainingLife;
    private float radius;
    private Transform owner;
    private bool launched;
    public static int ImpactCount { get; private set; }

    public void Launch(Vector3 heading, float velocity, float lifetime, float collisionRadius, Transform shooter)
    {
        direction = heading.normalized;
        speed = velocity;
        remainingLife = lifetime;
        radius = collisionRadius;
        owner = shooter;
        launched = true;
        Destroy(gameObject, lifetime);
    }
    private void FixedUpdate()
    {
        
        if (!launched) return;
        float step = speed * Mathf.Min(Time.fixedDeltaTime, remainingLife);
        if (FindHit(transform.position, direction, step, radius, owner, out RaycastHit hit, out Collider hitCollider))
        {
            EnemyHealth enemy = hitCollider.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
                enemy.TakeDamage(1);

            ImpactCount++;
            ShowImpact(hit.point, hit.normal, GetComponent<Renderer>().sharedMaterial);
            Destroy(gameObject);
            return;
        }
        transform.position += direction * step;
        remainingLife -= Time.fixedDeltaTime;
        if (remainingLife <= 0) Destroy(gameObject);
    }
    public static bool FindHit(Vector3 origin, Vector3 heading, float distance, float radius, Transform owner, out RaycastHit nearest)
    {
        return FindHit(origin, heading, distance, radius, owner, out nearest, out _);
    }
    public static bool FindHit(Vector3 origin, Vector3 heading, float distance, float radius, Transform owner, out RaycastHit nearest, out Collider hitCollider)
    {
        nearest = default;
        hitCollider = null;
        float closest = float.PositiveInfinity;
        bool found = false;
        foreach (Collider overlap in Physics.OverlapSphere(origin, radius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (owner && overlap.transform.IsChildOf(owner)) continue;
            hitCollider = overlap;
            nearest.point = origin;
            nearest.normal = -heading;
            return true;
        }
        foreach (RaycastHit hit in Physics.SphereCastAll(origin, radius, heading, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (owner && hit.transform.IsChildOf(owner)) continue;
            if (hit.distance >= closest) continue;
            closest = hit.distance;
            nearest = hit;
            hitCollider = hit.collider;
            found = true;
        }
        return found;
    }
    public static void ShowImpact(Vector3 point, Vector3 normal, Material material)
    {
        GameObject flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        flash.name = "Bullet impact";
        Collider collider = flash.GetComponent<Collider>();
        collider.enabled = false;
        Destroy(collider);
        flash.transform.position = point + normal * 0.03f;
        flash.transform.localScale = Vector3.one * 0.22f;
        flash.GetComponent<Renderer>().sharedMaterial = material;
        Destroy(flash, 0.09f);
    }
}

