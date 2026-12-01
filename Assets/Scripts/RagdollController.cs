using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

// Click on Saul, or walk him into the pillar, to knock him over:
// the Animator is switched off and physics takes over.
// Press the Stand Up button (or G) to get him back up. Press R to reset the scene.
public class RagdollController : MonoBehaviour
{
    public float hitForce = 60f;
    public GameObject standUpButton;   // only shown while he is on the ground

    Animator anim;
    CharacterController controller;
    PlayerController player;
    Rigidbody[] bodies;
    Collider[] limbColliders;
    bool isRagdoll;

    // The skeleton's starting pose, so we can put the bones back when he stands up
    Transform[] bones;
    Vector3[] startPositions;
    Quaternion[] startRotations;

    void Awake()
    {
        anim = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        player = GetComponent<PlayerController>();
        bodies = GetComponentsInChildren<Rigidbody>();
        limbColliders = System.Array.FindAll(GetComponentsInChildren<Collider>(), c => c != controller);

        bones = GetComponentsInChildren<Transform>();
        startPositions = new Vector3[bones.Length];
        startRotations = new Quaternion[bones.Length];
        for (int i = 0; i < bones.Length; i++)
        {
            startPositions[i] = bones[i].localPosition;
            startRotations[i] = bones[i].localRotation;
        }

        SetRagdoll(false);
    }

    void SetRagdoll(bool on)
    {
        isRagdoll = on;
        foreach (var rb in bodies) rb.isKinematic = !on;      // physics on/off
        foreach (var col in limbColliders) col.enabled = on;  // limb colliders on/off
        anim.enabled = !on;                                   // animation off when ragdoll
        controller.enabled = !on;
        player.enabled = !on;
        if (standUpButton != null) standUpButton.SetActive(on);
    }

    void Update()
    {
        var mouse = Mouse.current;
        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        if (mouse != null && !isRagdoll && !overUI && mouse.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
            // The CharacterController is a capsule collider around him, so the ray can hit it
            if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.transform.IsChildOf(transform))
            {
                KnockDown(hit.point, ray.direction * hitForce);
            }
        }

        var kb = Keyboard.current;
        if (kb != null && kb.gKey.wasPressedThisFrame) StandUp();
        if (kb != null && kb.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // Called by Unity when the CharacterController walks into something
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (!isRagdoll && hit.collider.CompareTag("Pillar"))
        {
            // Push him back off the pillar, slightly upwards
            Vector3 push = (hit.normal + Vector3.up * 0.3f).normalized * hitForce;
            KnockDown(hit.point, push);
        }
    }

    void KnockDown(Vector3 point, Vector3 force)
    {
        SetRagdoll(true);
        Rigidbody closest = ClosestBody(point);
        closest.AddForceAtPosition(force, point, ForceMode.Impulse);
    }

    // Called by the Stand Up button (and the G key)
    public void StandUp()
    {
        if (!isRagdoll) return;

        // 1. Find where his body ended up, and the floor underneath it
        Vector3 hips = anim.GetBoneTransform(HumanBodyBones.Hips).position;
        Vector3 standPoint = new Vector3(hips.x, transform.position.y, hips.z);
        float nearest = Mathf.Infinity;
        foreach (var hit in Physics.RaycastAll(hips + Vector3.up, Vector3.down, 5f))
        {
            // ignore his own body parts, and keep the closest floor below him
            if (!hit.collider.transform.IsChildOf(transform) && hit.distance < nearest)
            {
                nearest = hit.distance;
                standPoint = hit.point;
            }
        }

        // 2. Turn physics off and put the skeleton back in its normal pose
        SetRagdoll(false);
        for (int i = 0; i < bones.Length; i++)
        {
            if (bones[i] == transform) continue;
            bones[i].localPosition = startPositions[i];
            bones[i].localRotation = startRotations[i];
        }

        // 3. Move the whole character to where he fell; the Animator starts again from Idle
        controller.enabled = false;
        transform.position = standPoint;
        controller.enabled = true;
    }

    Rigidbody ClosestBody(Vector3 point)
    {
        Rigidbody best = bodies[0];
        foreach (var rb in bodies)
        {
            if ((rb.worldCenterOfMass - point).sqrMagnitude < (best.worldCenterOfMass - point).sqrMagnitude)
                best = rb;
        }
        return best;
    }
}
