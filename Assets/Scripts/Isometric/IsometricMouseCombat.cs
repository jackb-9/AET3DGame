using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent, RequireComponent(typeof(PlayerController))]
[DefaultExecutionOrder(200)]
public class IsometricMouseCombat : MonoBehaviour
{
    public Camera aimCamera;
    public Transform aimPivot;
    public Transform muzzle;
    public IsometricBullet bulletPrefab;
    [Min(1f)] public float bulletSpeed = 30f;
    [Min(0.1f)] public float bulletLifetime = 2f;
    [Min(0f)] public float shotInterval = 0.12f;
    [Min(0.01f)] public float bulletRadius = 0.09f;
    [Header("Triple Shot")]
    [Range(1f, 30f)] public float tripleShotSpreadAngle = 10f;
    [SerializeField] private bool tripleShotEnabled;
    public bool TripleShotEnabled => tripleShotEnabled;
    public void EnableTripleShot() { tripleShotEnabled = true; }
    [Header("Crosshair")]
    [Tooltip("Drop a PNG or other image here. Leave empty to use the default drawn crosshair.")]
    public Texture2D crosshairImage;
    [Tooltip("Image width and height in screen pixels. The image is centered on the aim point.")]
    public Vector2 crosshairImageSize = new Vector2(32f, 32f);
    [Tooltip("Color of the default crosshair when no image is assigned.")]
    public Color crosshairColor = new Color(0.35f, 1f, 0.85f, 1f);
    public Vector3 AimPoint { get; private set; }
    public int ShotsFired { get; private set; }
    public Vector3 LastShotDirection { get; private set; }
    private PlayerController player;
    private float nextShot;
    private CursorLockMode previousLock;
    private bool previousVisible;

    private void Awake() { player = GetComponent<PlayerController>(); }
    private void OnEnable() { previousLock = Cursor.lockState; previousVisible = Cursor.visible; }
    private void Start() { SetGameCursor(); }
    private void OnDisable() { Cursor.lockState = previousLock; Cursor.visible = previousVisible; }
    private void SetGameCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;
    }
    private bool HasPointer()
    {
        Vector3 p = Input.mousePosition;
        return Application.isFocused && p.x >= 0 && p.y >= 0 && p.x < Screen.width && p.y < Screen.height;
    }
    private void LateUpdate()
    {
        if (Time.timeScale <= 0f || !HasPointer() || !player.IsControlEnabled) return;
        SetGameCursor();
        if (!aimCamera) aimCamera = Camera.main;
        if (!aimCamera || !aimPivot || !muzzle) return;
        // A horizontal plane at muzzle height keeps bullets level and their screen path through the crosshair.
        Ray ray = aimCamera.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, new Vector3(0, muzzle.position.y, 0));
        if (!plane.Raycast(ray, out float distance)) return;
        AimPoint = ray.GetPoint(distance);
        Vector3 direction = AimPoint - aimPivot.position;
        direction.y = 0;
        if (direction.sqrMagnitude < 0.001f) return;
        aimPivot.rotation = Quaternion.LookRotation(direction);
        if (Input.GetMouseButtonDown(0) && Time.time >= nextShot &&
            !(EventSystem.current && EventSystem.current.IsPointerOverGameObject()))
        {
            Vector3 shotDirection = AimPoint - muzzle.position;
            shotDirection.y = 0f;
            Fire(shotDirection.sqrMagnitude > 0.001f ? shotDirection.normalized : direction.normalized);
            nextShot = Time.time + shotInterval;
        }
    }
    private void Fire(Vector3 direction)
    {
        if (!bulletPrefab || !aimPivot || !muzzle || direction.sqrMagnitude < 0.001f) return;
        direction.Normalize();
        FireProjectile(direction);
        if (tripleShotEnabled)
        {
            FireProjectile(Quaternion.AngleAxis(-tripleShotSpreadAngle, Vector3.up) * direction);
            FireProjectile(Quaternion.AngleAxis(tripleShotSpreadAngle, Vector3.up) * direction);
        }
        LastShotDirection = direction;
        ShotsFired++;
    }
    private void FireProjectile(Vector3 direction)
    {
        // Sweep from the player to the muzzle so a barrel inside a wall cannot fire through it.
        Vector3 origin = aimPivot.position;
        origin.y = muzzle.position.y;
        Vector3 spawn = muzzle.position;
        Vector3 barrelReach = spawn - origin;
        float length = barrelReach.magnitude;
        if (length > 0.001f && IsometricBullet.FindHit(origin, barrelReach / length, length, bulletRadius, transform, out RaycastHit hit, out Collider hitCollider))
        {
            EnemyHealth enemy = hitCollider.GetComponentInParent<EnemyHealth>();
            if (enemy) enemy.TakeDamage(1);
            IsometricBullet.ShowImpact(hit.point, hit.normal, bulletPrefab.GetComponent<Renderer>().sharedMaterial);
            return;
        }
        IsometricBullet bullet = Instantiate(bulletPrefab, spawn, Quaternion.LookRotation(direction));
        bullet.Launch(direction, bulletSpeed, bulletLifetime, bulletRadius, transform);
    }
    private void OnGUI()
    {
        if (Time.timeScale <= 0 || !HasPointer() || !player || !player.IsControlEnabled) return;
        Vector2 p = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
        Color old = GUI.color;
        if (crosshairImage)
        {
            float width = Mathf.Max(1f, crosshairImageSize.x);
            float height = Mathf.Max(1f, crosshairImageSize.y);
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(p.x - width * 0.5f, p.y - height * 0.5f, width, height),
                crosshairImage, ScaleMode.ScaleToFit, true);
        }
        else
        {
            GUI.color = Color.black;
            DrawCross(p, 3f, 11f);
            GUI.color = crosshairColor;
            DrawCross(p, 1f, 10f);
        }
        GUI.color = old;
    }
    private static void DrawCross(Vector2 p, float width, float reach)
    {
        Texture2D white = Texture2D.whiteTexture;
        GUI.DrawTexture(new Rect(p.x - reach, p.y - width / 2, reach - 4, width), white);
        GUI.DrawTexture(new Rect(p.x + 4, p.y - width / 2, reach - 4, width), white);
        GUI.DrawTexture(new Rect(p.x - width / 2, p.y - reach, width, reach - 4), white);
        GUI.DrawTexture(new Rect(p.x - width / 2, p.y + 4, width, reach - 4), white);
        GUI.DrawTexture(new Rect(p.x - 1, p.y - 1, 2, 2), white);
    }
}



