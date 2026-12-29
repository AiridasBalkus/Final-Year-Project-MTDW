using UnityEngine;

// Whoosh on the "AttackHit" animation event, whether or not the swing connects. Needs to be on the Animator's object.
public class SwingAudio : MonoBehaviour
{
    public AudioSource source;
    public AudioClip[] clips;
    public float pitch = 1f; // lower for bigger weapons
    public float volume = 0.6f;

    public void AttackHit()
    {
        source.pitch = pitch * Random.Range(0.94f, 1.06f);
        source.PlayOneShot(clips[Random.Range(0, clips.Length)], volume);
    }
}
