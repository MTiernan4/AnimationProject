using UnityEngine;
using UnityEngine.InputSystem;

// Moves Saul and tells the Animator what to play.
// WASD = move, Left Shift = run, E = wave, Space = jump
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 1.5f;
    public float runSpeed = 4f;
    public float turnSpeed = 540f;
    public float jumpHeight = 1f;
    public float gravity = -15f;
    public Transform cameraTransform;   // movement is relative to the camera

    Animator anim;
    CharacterController controller;
    float verticalVelocity;

    void Awake()
    {
        anim = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // 1. Read the keys
        Vector2 input = Vector2.zero;
        if (kb.wKey.isPressed) input.y += 1;
        if (kb.sKey.isPressed) input.y -= 1;
        if (kb.dKey.isPressed) input.x += 1;
        if (kb.aKey.isPressed) input.x -= 1;
        input = Vector2.ClampMagnitude(input, 1f);
        bool running = kb.leftShiftKey.isPressed;

        // 2. Work out the direction relative to the camera
        Vector3 forward = cameraTransform ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform ? cameraTransform.right : Vector3.right;
        forward.y = 0; right.y = 0;
        Vector3 move = (forward.normalized * input.y + right.normalized * input.x);

        // 3. Turn to face where he is walking
        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        // 4. Gravity and jumping
        bool grounded = controller.isGrounded;
        if (grounded && verticalVelocity < 0) verticalVelocity = -2f;
        if (grounded && kb.spaceKey.wasPressedThisFrame)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            anim.SetTrigger("Jump");
        }
        verticalVelocity += gravity * Time.deltaTime;

        // 5. Move
        float speed = running ? runSpeed : walkSpeed;
        controller.Move((move * speed + Vector3.up * verticalVelocity) * Time.deltaTime);

        // 6. Send values to the Animator
        // Speed drives the blend tree: 0 = idle, 1 = walk, 2 = run
        float blend = input.magnitude * (running ? 2f : 1f);
        anim.SetFloat("Speed", blend, 0.1f, Time.deltaTime);
        anim.SetBool("Grounded", controller.isGrounded);

        if (kb.eKey.wasPressedThisFrame) anim.SetTrigger("Wave");
    }
}
