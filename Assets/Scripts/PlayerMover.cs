using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(CharacterController))]
public class PlayerMover : MonoBehaviour
{
    [Header("Movement")]
    [Min(0f)] public float moveSpeed = 6f;
    [Min(1f)] public float sprintMultiplier = 1.5f;
    [Min(0f)] public float turnSpeed = 150f;

    [Header("Gravity")]
    public float gravity = -20f;

    private CharacterController controller;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float movement = 0f;
        float turning = 0f;
        bool sprinting = false;

#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            movement = (keyboard.wKey.isPressed ? 1f : 0f)
                     - (keyboard.sKey.isPressed ? 1f : 0f);

            turning = (keyboard.dKey.isPressed ? 1f : 0f)
                    - (keyboard.aKey.isPressed ? 1f : 0f);

            sprinting = keyboard.leftShiftKey.isPressed
                     || keyboard.rightShiftKey.isPressed;
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        movement = (Input.GetKey(KeyCode.W) ? 1f : 0f)
                 - (Input.GetKey(KeyCode.S) ? 1f : 0f);

        turning = (Input.GetKey(KeyCode.D) ? 1f : 0f)
                - (Input.GetKey(KeyCode.A) ? 1f : 0f);

        sprinting = Input.GetKey(KeyCode.LeftShift)
                 || Input.GetKey(KeyCode.RightShift);
#endif

        // Turn the player left or right.
        transform.Rotate(
            0f,
            turning * turnSpeed * Time.deltaTime,
            0f
        );

        float speed = moveSpeed * (sprinting ? sprintMultiplier : 1f);

        // Keep movement horizontal, even if the player is tilted.
        Vector3 forward = Vector3.ProjectOnPlane(
            transform.forward,
            Vector3.up
        ).normalized;

        if (controller.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;

        verticalSpeed += gravity * Time.deltaTime;

        Vector3 velocity = forward * movement * speed;
        velocity.y = verticalSpeed;

        controller.Move(velocity * Time.deltaTime);
    }
}