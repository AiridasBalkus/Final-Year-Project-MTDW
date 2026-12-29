using System;
using Unity.Cinemachine;
using UnityEngine;

// Hit-stop, camera shake, sparks and sound for every hit the player lands or takes. Sits on the player.
public class ImpactFeedback : MonoBehaviour
{
    [Serializable]
    public class Impact
    {
        public AudioClip[] clips;
        public float volume = 1f;
        public float stopTime = 0.05f; // real seconds
        public float shake = 0.2f;     // multiplied by the attack's damage multiplier
        public int sparks = 12;
        public Color sparkColor = Color.white;
    }

    public CombatStats player;
    public CinemachineImpulseSource impulse;
    public ParticleSystem sparks;
    public AudioSource source;
    public float hitHeight = 1.2f; // metres up the target, at scale 1

    public Impact hit;
    public Impact kill;
    public Impact playerHurt;
    public Impact block;
    public Impact guardBreak;

    // not 0: GamePause uses 0, so this never undoes a pause
    const float StopScale = 0.02f;

    float stopUntil;

    void OnEnable() => HitResolver.Landed += OnLanded;

    void OnDisable()
    {
        HitResolver.Landed -= OnLanded;
        EndStop();
    }

    void OnLanded(HitResolver attacker, CombatStats target, HitResult result)
    {
        Impact impact = Pick(target, result);
        Vector3 away = (target.transform.position - attacker.transform.position).Flat().normalized;

        source.pitch = UnityEngine.Random.Range(0.94f, 1.06f);
        source.PlayOneShot(impact.clips[UnityEngine.Random.Range(0, impact.clips.Length)], impact.volume);
        impulse.GenerateImpulseWithVelocity(away * (impact.shake * attacker.attack.attackMultiplier));

        // on the side of the target that faces the attacker
        sparks.transform.position = target.transform.position + Vector3.up * (hitHeight * target.transform.localScale.y) - away * 0.3f;
        sparks.transform.rotation = Quaternion.LookRotation(-away);
        ParticleSystem.MainModule main = sparks.main;
        main.startColor = impact.sparkColor;
        sparks.Emit(impact.sparks);

        if (Time.timeScale == 0f) return;
        Time.timeScale = StopScale;
        stopUntil = Time.unscaledTime + impact.stopTime;
    }

    Impact Pick(CombatStats target, HitResult result)
    {
        if (result == HitResult.GuardBroken) return guardBreak;
        if (result == HitResult.Blocked) return block;
        if (target == player) return playerHurt;
        return target.IsDead ? kill : hit;
    }

    void Update()
    {
        if (Time.unscaledTime >= stopUntil) EndStop();
    }

    void EndStop()
    {
        if (Time.timeScale == StopScale) Time.timeScale = 1f;
    }
}
