using UnityEngine;

// Meta channels: the Walk and Run clips have Animation Events on each foot contact
// that call Footstep("L") or Footstep("R"). The Wave clip calls WaveSound().
[RequireComponent(typeof(AudioSource))]
public class FootstepEffects : MonoBehaviour
{
    public AudioClip[] footstepSounds;
    public AudioClip waveSound;
    public AudioClip landSound;
    public ParticleSystem dustPrefab;
    public Transform leftFoot;
    public Transform rightFoot;

    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    // Called by an Animation Event
    public void Footstep(AnimationEvent e)
    {
        // Walk and Run both play in the blend tree, so only react to the stronger one
        if (e.animatorClipInfo.weight < 0.5f) return;

        // Effect 1: footstep sound
        if (footstepSounds.Length > 0)
        {
            source.pitch = Random.Range(0.9f, 1.1f);
            source.PlayOneShot(footstepSounds[Random.Range(0, footstepSounds.Length)], 0.6f);
        }

        // Effect 2: dust puff at the foot
        Transform foot = e.stringParameter == "R" ? rightFoot : leftFoot;
        if (dustPrefab != null && foot != null)
        {
            Vector3 pos = new Vector3(foot.position.x, transform.position.y + 0.02f, foot.position.z);
            Instantiate(dustPrefab, pos, Quaternion.identity);
        }
    }

    // Called by an Animation Event on the Wave clip
    public void WaveSound()
    {
        if (waveSound != null) source.PlayOneShot(waveSound);
    }

    // Called by the Animation Event already on the Starter Assets JumpLand clip
    public void OnLand(AnimationEvent e)
    {
        if (landSound != null) source.PlayOneShot(landSound, 0.8f);
    }
}
