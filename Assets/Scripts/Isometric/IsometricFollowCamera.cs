using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(Camera))]
[DefaultExecutionOrder(100)]
public class IsometricFollowCamera : MonoBehaviour
{
    public Transform target;
    [Range(20f, 70f)] public float pitch = 35.264f;
    public float yaw = 45f;
    [Min(1f)] public float distance = 22f;
    [Min(1f)] public float orthographicSize = 8f;
    [Min(0.01f)] public float followSmoothTime = 0.12f;
    public Vector3 focusOffset = new Vector3(0, 0.5f, 0);
    private Vector3 velocity;
    private bool snap = true;

    private void OnEnable() { snap = true; }
    private void Start() { ApplyPose(true); }
    private void LateUpdate() { if (Time.timeScale > 0f) ApplyPose(snap); }

    public void ApplyPose(bool immediately)
    {
        if (!target) return;
        Camera view = GetComponent<Camera>();

        if (view.orthographic) view.orthographicSize = orthographicSize;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 desired = target.position + focusOffset - rotation * Vector3.forward * distance;
        if (immediately || (transform.position - desired).sqrMagnitude > 900f)
        {
            transform.position = desired;
            velocity = Vector3.zero;
        }
        else transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, followSmoothTime);
        transform.rotation = rotation;
        snap = false;
    }
}


