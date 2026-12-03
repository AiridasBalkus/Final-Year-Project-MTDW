using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Pause menu and end-of-demo screen in Area01, driven through a virtual gamepad so the real input path is used.
// 1. Start pauses: timeScale 0, cursor free, Resume selected
// 2. while paused, attack/dodge/block/heal and both sticks do nothing (no state change, no movement, no camera turn)
// 3. A on Resume unpauses: timeScale 1, cursor locked, nothing leaks through, the camera turns again
// 4. Restart from Checkpoint after resting: respawn at the checkpoint, refilled, a killed enemy back at spawn
// 5. Start does nothing during the death screen
// 6. walking into the boss arena shows END OF DEMO, pauses gameplay, and Start can't open the pause menu over it
// Timing uses real time, Time.time stops while paused. Play mode only: Enemy B and the hall enemies are switched off.
public class MenuFlowTest : PlayModeTest
{
    public override string Name => "MenuFlow";

    Gamepad pad;
    PauseMenu menu;
    EndOfDemoScreen endOfDemo;
    GameLoop gameLoop;
    GamePause gamePause;
    DeathScreen deathScreen;
    PlayerInputHandler input;
    HealFlask flask;
    CinemachineOrbitalFollow orbit;
    Checkpoint checkpoint;
    EnemyBrain startEnemy;

    int phase;
    float phaseStart;
    bool acted;
    Vector3 heldPosition;
    float heldOrbit;

    float Clock => Time.realtimeSinceStartup;

    protected override void Setup()
    {
        menu = Object.FindAnyObjectByType<PauseMenu>();
        endOfDemo = Object.FindAnyObjectByType<EndOfDemoScreen>();
        gameLoop = Object.FindAnyObjectByType<GameLoop>();
        gamePause = Object.FindAnyObjectByType<GamePause>();
        deathScreen = Object.FindAnyObjectByType<DeathScreen>();
        input = Fsm.GetComponent<PlayerInputHandler>();
        flask = Fsm.GetComponent<HealFlask>();
        orbit = GameObject.Find("CM_FreeLook").GetComponent<CinemachineOrbitalFollow>();
        checkpoint = GameObject.Find("Checkpoint_01").GetComponent<Checkpoint>();
        startEnemy = GameObject.Find("EnemyA_Start").GetComponent<EnemyBrain>();
        foreach (string n in new[] { "EnemyB_Corridor", "EnemyA_Hall_1", "EnemyA_Hall_2", "EnemyA_Hall_3" })
            GameObject.Find(n).SetActive(false);

        pad = InputSystem.AddDevice<Gamepad>("MenuFlowTestPad");
        Next(1, "1. Start pauses");
    }

    protected override void Teardown()
    {
        if (pad != null) InputSystem.RemoveDevice(pad);
        pad = null;
    }

    void Next(int next, string description)
    {
        phase = next;
        phaseStart = Clock;
        acted = false;
        Log("--- " + description);
    }

    void Press(GamepadState state) => InputSystem.QueueStateEvent(pad, state);
    void ReleaseAll() => InputSystem.QueueStateEvent(pad, new GamepadState());
    static GamepadState Button(GamepadButton button) => new GamepadState().WithButton(button);

    string Selected => EventSystem.current.currentSelectedGameObject != null ? EventSystem.current.currentSelectedGameObject.name : "none";

    protected override bool Step(float now)
    {
        float t = Clock - phaseStart;
        if (t > 15f)
        {
            Check($"part {phase} finishes in time", false);
            return true;
        }

        switch (phase)
        {
            case 1:
                if (!acted) { Press(Button(GamepadButton.Start)); acted = true; break; }
                if (t < 0.2f) break;
                ReleaseAll();
                Check($"Start opens the pause menu (open {menu.IsOpen})", menu.IsOpen && menu.panel.activeSelf);
                Check($"timeScale {Time.timeScale}", Time.timeScale == 0f);
                Check($"cursor free while paused ({Cursor.lockState}, visible {Cursor.visible})", Cursor.lockState == CursorLockMode.None && Cursor.visible);
                Check($"Resume selected for the gamepad ({Selected})", Selected == "Resume");
                Next(2, "2. gameplay input blocked while paused");
                break;

            case 2:
                if (t < 0.1f) break;
                if (!acted)
                {
                    acted = true;
                    heldPosition = Fsm.transform.position;
                    heldOrbit = orbit.HorizontalAxis.Value;
                    // attack, dodge, block, heal held with both sticks pushed
                    GamepadState s = new GamepadState { leftStick = new Vector2(0f, 1f), rightStick = new Vector2(1f, 0f) }
                        .WithButton(GamepadButton.West).WithButton(GamepadButton.East)
                        .WithButton(GamepadButton.LeftShoulder).WithButton(GamepadButton.North);
                    Press(s);
                    break;
                }
                if (t < 0.6f) break;
                Check($"player input off ({input.enabled}), Move {input.Move}, block held {input.BlockHeld}", !input.enabled && input.Move == Vector2.zero && !input.BlockHeld);
                Check($"no action started while paused ({Fsm.State})", Fsm.State == CombatState.Locomotion);
                float moved = FlatDistance(Fsm.transform.position, heldPosition);
                Check($"player didn't move ({moved:F3} m)", moved < 0.001f);
                float turned = Mathf.Abs(orbit.HorizontalAxis.Value - heldOrbit);
                Check($"camera didn't turn ({turned:F3} deg)", turned < 0.001f);
                ReleaseAll();
                Next(3, "3. A on Resume unpauses");
                break;

            case 3:
                if (t < 0.1f) break;
                if (!acted) { Press(Button(GamepadButton.South)); acted = true; break; }
                // A stays held for a moment after the menu closes: a held button must not start an action
                if (t < 0.4f) break;
                ReleaseAll();
                if (t < 0.7f) break;
                Check($"Resume closes the menu (open {menu.IsOpen}), timeScale {Time.timeScale}", !menu.IsOpen && !menu.panel.activeSelf && Time.timeScale == 1f);
                Check($"cursor locked again ({Cursor.lockState}, visible {Cursor.visible})", Cursor.lockState == CursorLockMode.Locked && !Cursor.visible);
                Check($"player input back on ({input.enabled}, look {gamePause.lookInput.enabled})", input.enabled && gamePause.lookInput.enabled);
                Check($"nothing pressed while paused leaks through ({Fsm.State})", Fsm.State == CombatState.Locomotion);
                heldOrbit = orbit.HorizontalAxis.Value;
                Press(new GamepadState { rightStick = new Vector2(1f, 0f) });
                Next(31, "3b. the camera turns again");
                break;

            case 31:
                if (t < 0.4f) break;
                ReleaseAll();
                float turnedAfter = Mathf.Abs(Mathf.DeltaAngle(orbit.HorizontalAxis.Value, heldOrbit));
                Check($"right stick turns the camera after resuming ({turnedAfter:F1} deg)", turnedAfter > 5f);
                Next(4, "4. Restart from Checkpoint");
                break;

            case 4:
                if (!acted)
                {
                    acted = true;
                    gameLoop.Rest(checkpoint);
                    startEnemy.GetComponent<CombatStats>().TakeDamage(9999);
                    PlayerStats.TakeDamage(50);
                    PlayerStamina.Spend(60f);
                    flask.UseCharge();
                    Teleport(new Vector3(0f, 0f, 30f), Vector3.forward);
                    menu.Open();
                    break;
                }
                if (t < 0.3f) break;
                if (menu.IsOpen)
                {
                    Check("menu open before restarting", Time.timeScale == 0f);
                    menu.restartButton.onClick.Invoke();
                    break;
                }
                if (t < 0.6f) break;
                float off = FlatDistance(Fsm.transform.position, checkpoint.respawnPoint.position);
                Check($"respawned at Checkpoint_01 ({off:F2} m off)", off < 0.2f);
                Check($"health {PlayerStats.Health}/{PlayerStats.MaxHealth}, stamina {PlayerStamina.Current:F0}/{PlayerStamina.Max:F0}, charges {flask.Charges}/{flask.maxCharges} refilled",
                    PlayerStats.Health == PlayerStats.MaxHealth && Mathf.Approximately(PlayerStamina.Current, PlayerStamina.Max) && flask.Charges == flask.maxCharges);
                CombatStats enemy = startEnemy.GetComponent<CombatStats>();
                float enemyOff = FlatDistance(startEnemy.transform.position, startEnemy.SpawnPoint);
                Check($"killed enemy reset: alive {enemy.Health}/{enemy.MaxHealth}, {enemyOff:F2} m from spawn, {startEnemy.StatePath}",
                    !enemy.IsDead && enemy.Health == enemy.MaxHealth && enemyOff < 0.2f && startEnemy.StatePath == "Idle");
                Check($"unpaused, menu closed, no death screen (timeScale {Time.timeScale}, {Fsm.State})",
                    Time.timeScale == 1f && !menu.IsOpen && !deathScreen.Visible && Fsm.State == CombatState.Locomotion && input.enabled);
                Next(5, "5. Start does nothing on the death screen");
                break;

            case 5:
                if (!acted) { acted = true; PlayerStats.TakeDamage(9999); break; }
                if (t < 0.5f) break;
                if (t < 0.7f) { Press(Button(GamepadButton.Start)); break; }
                if (t < 0.9f) break;
                ReleaseAll();
                if (t < 1.1f) break;
                Check($"pause refused during YOU DIED (open {menu.IsOpen}, timeScale {Time.timeScale}, death screen {deathScreen.Visible})",
                    deathScreen.Visible && !menu.IsOpen && Time.timeScale == 1f);
                Next(51, "5b. wait for the respawn");
                break;

            case 51:
                if (deathScreen.Visible || Fsm.State == CombatState.Dead) break;
                Check("respawned after the death screen", Fsm.State == CombatState.Locomotion);
                Next(6, "6. entering the boss arena");
                break;

            case 6:
                if (t < 0.3f) break;
                if (!acted)
                {
                    acted = true;
                    Check("end-of-demo screen hidden before the arena", !endOfDemo.Visible && !endOfDemo.panel.activeSelf);
                    Teleport(new Vector3(0f, 0f, 75f), Vector3.forward);
                    break;
                }
                if (t < 0.6f) break;
                Check($"END OF DEMO shown (visible {endOfDemo.Visible})", endOfDemo.Visible && endOfDemo.panel.activeSelf);
                Check($"gameplay paused (timeScale {Time.timeScale}, input {input.enabled}, look {gamePause.lookInput.enabled})",
                    Time.timeScale == 0f && !input.enabled && !gamePause.lookInput.enabled);
                Check($"cursor free ({Cursor.lockState}), Return to Main Menu selected ({Selected})",
                    Cursor.lockState == CursorLockMode.None && Cursor.visible && Selected == "ReturntoMainMenu");
                Press(Button(GamepadButton.Start));
                Next(61, "6b. Start does nothing on END OF DEMO");
                break;

            case 61:
                if (t < 0.3f) break;
                ReleaseAll();
                Check($"pause refused over END OF DEMO (open {menu.IsOpen}, end {endOfDemo.Visible})", !menu.IsOpen && !menu.panel.activeSelf && endOfDemo.Visible);
                return true;
        }
        return false;
    }
}
