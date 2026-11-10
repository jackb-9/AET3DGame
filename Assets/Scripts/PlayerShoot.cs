using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerShoot : MonoBehaviour
{
    [Header("References")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Tooltip("The object whose forward direction matches the character's facing direction.")]
    public Transform facingDirection;

    [Header("Weapon Settings")]
    [Min(1)] public int magazineSize = 12;
    [Min(0.01f)] public float reloadTime = 2f;
    [Min(0.01f)] public float shotsPerSecond = 5f;
    public bool automatic = true;
    public bool autoReload = true;

    [Header("Projectile Settings")]
    [Min(0.01f)] public float bulletSpeed = 30f;
    [Min(0.01f)] public float bulletLifetime = 3f;
    [Min(0f)] public float damage = 20f;

    public int CurrentAmmo { get; private set; }
    public bool IsReloading { get; private set; }

    private float nextShotTime;
    private float reloadFinishTime;

    private void Awake()
    {
        CurrentAmmo = magazineSize;

        if (facingDirection == null)
            facingDirection = transform;
    }

    private void Update()
    {
        if (IsReloading && Time.time >= reloadFinishTime)
        {
            CurrentAmmo = magazineSize;
            IsReloading = false;
        }

        bool shoot = false;
        bool reload = false;

#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null)
        {
            shoot = automatic
                ? Mouse.current.leftButton.isPressed
                : Mouse.current.leftButton.wasPressedThisFrame;
        }

        reload = Keyboard.current != null
            && Keyboard.current.rKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        shoot = automatic
            ? Input.GetMouseButton(0)
            : Input.GetMouseButtonDown(0);

        reload = Input.GetKeyDown(KeyCode.R);
#endif

        if (reload)
            Reload();

        if (shoot)
            Shoot();
    }

    public void Shoot()
    {
        if (IsReloading || Time.time < nextShotTime)
            return;

        if (CurrentAmmo <= 0)
        {
            if (autoReload)
                Reload();

            return;
        }

        if (bulletPrefab == null || firePoint == null)
            return;

        Vector3 direction = facingDirection.forward;

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.LookRotation(direction)
        );

        Projectile projectile = bullet.GetComponent<Projectile>();

        // Adds the projectile behavior if it isn't already on your prefab.
        if (projectile == null)
            projectile = bullet.AddComponent<Projectile>();

        projectile.Initialize(
            direction,
            bulletSpeed,
            damage,
            bulletLifetime,
            gameObject
        );

        CurrentAmmo--;
        nextShotTime = Time.time + 1f / shotsPerSecond;

        if (CurrentAmmo == 0 && autoReload)
            Reload();
    }

    public void Reload()
    {
        if (IsReloading || CurrentAmmo >= magazineSize)
            return;

        IsReloading = true;
        reloadFinishTime = Time.time + reloadTime;
    }
}