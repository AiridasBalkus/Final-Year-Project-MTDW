using System.Collections;
using UnityEngine;

// Boss fight flow: start, reset on respawn (GameLoop resets the boss), victory on its death.
public class BossFight : MonoBehaviour
{
    public EnemyBrain boss;
    public BossDoor door;
    public BossHealthBar healthBar;
    public VictoryScreen victory;
    public GameLoop gameLoop;
    public float victoryDelay = 2f; // seconds, lets the fall play

    public bool Active { get; private set; }
    public bool Won { get; private set; }
    public bool CanStart => !Active && !Won;

    CombatStats bossStats;

    void Awake()
    {
        bossStats = boss.GetComponent<CombatStats>();
    }

    void OnEnable()
    {
        bossStats.Died += OnBossDied;
        gameLoop.Respawned += OnRespawned;
    }

    void OnDisable()
    {
        bossStats.Died -= OnBossDied;
        gameLoop.Respawned -= OnRespawned;
    }

    public void Begin()
    {
        if (!CanStart) return;
        Active = true;
        Debug.Log("[Level] boss fight started");
        door.CloseAndLock();
        healthBar.Show();
        boss.Engage();
    }

    void OnBossDied()
    {
        Active = false;
        Won = true;
        Debug.Log("[Level] boss defeated");
        door.Open();
        healthBar.Hide();
        StartCoroutine(ShowVictory());
    }

    IEnumerator ShowVictory()
    {
        yield return new WaitForSeconds(victoryDelay);
        victory.Show();
    }

    void OnRespawned()
    {
        if (Won || !Active) return;
        Active = false;
        Debug.Log("[Level] boss fight reset");
        door.Open();
        healthBar.Hide();
    }
}
