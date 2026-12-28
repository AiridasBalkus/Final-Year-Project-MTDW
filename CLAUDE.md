# MTDW – Souls-like vertical slice (final year project)

## Tech stack
- Unity 6.6 (6000.6), Windows PC target. Check installed package versions in Packages/manifest.json before using an API.
- New Input System ONLY (com.unity.inputsystem) using an Input Actions asset with a generated C# class. Never use UnityEngine.Input or the legacy Input Manager.
- Cinemachine package 6.6.0, Cinemachine 3-style API ONLY (namespace Unity.Cinemachine: CinemachineCamera, CinemachineOrbitalFollow, CinemachineRotationComposer, CinemachineInputAxisController, CinemachineTargetGroup). Never use Cinemachine 2 APIs (CinemachineVirtualCamera, CinemachineFreeLook).
- Locomotion is code-driven, not root motion. Speeds are m/s from data: PlayerMovementConfig for the player, EnemyConfig ranges for enemies (each instance rolls its own walk/run speed in Awake). Code moves the character in OnAnimatorMove (CharacterController.Move for the player, agent.nextPosition for enemies; the NavMeshAgent only plans paths). Rotation is handled in code.
- The animation follows the movement: blend tree positions are each clip's measured root speed in m/s (at scale 1; EnemyMotor divides by the enemy's scale) and are fed the real velocity, and the LocoSpeedMult state multiplier (Movement/LocoPlayback) stretches playback where no clip mix matches, so feet don't slide. If clips change, re-measure their speed in play mode (AnimationClip.averageSpeed is wrong for Run_Forward).
- Attacks, the dodge and the enemy death use the clip's root motion along facing (sideways drift removed, backward kept), scaled by data (AttackData.lungeScale, PlayerMovementConfig.dodgeDistanceScale). AttackData.lungeDistance adds a code-driven lunge (Movement/AttackLunge) read from the attack state's normalised time, so it scales with the swing speed, and stops short of the target (PlayerMovementConfig.lungeStopDistance from the player's lock-on target, EnemyConfig.minDistance for enemies); attack states are tagged "Attack".
- Free (unlocked) player movement always moves along facing and slows while turning hard, since it only has forward clips; locked-on movement can go any direction (strafe clips), capped at lockedRunSpeed.
- During a swing's wind-up the player still turns at PlayerMovementConfig.attackTurnSpeed (towards the lock-on target, flattened, or the stick when free); from AttackHit on it's committed (PlayerLocomotion.ActionTurnSpeed, set by the FSM).
- The Player animator has an UpperBody override layer (avatar mask: arms, hands, head) for the block (IsBlocking, BlockHit, BlockPose lowers the guard) and the heal (IsHealing), so the legs keep the walk/strafe from the base layer.

## Design rules
- Scope: one area + boss room, two enemy types. Don't add features beyond the task.
- Enemy AI is a hierarchical FSM (not behaviour trees). Enemy types are config + prefab variants: Enemy B is EnemyB_Config, an Animator Override Controller on EnemyA.controller and a scaled variant of the EnemyA prefab with its own mesh. Enemy A also uses an override (EnemyA_Clips) so its slash and death differ from the player's slash and the other enemies' death. States derive from EnemyState (gives them the brain).
- AttackData.hyperArmour: a poise break during that attack (wind-up or swing) doesn't stagger it; damage still applies. Enemy B's heavy has it.
- Retaliation (EnemyConfig.retaliateHits/Window/Attack, 0 = off): that many hits taken outside its own attacks within the window force retaliateAttack straight away (EnemyCombatState.StartAttack, no reach or cooldown check). Enemy B and the boss sweep on 3 hits in 1.8 s (three mashed slashes take 1.4 s, so retune it if the slash speed changes), so mashing gets punished and hit-and-back-off doesn't. A stagger clears the count.
- Combat is event-driven with NO colliders/hitboxes: animation events trigger computation (e.g. "AttackHit" resolves a hit).
- Dodging uses an invincibility window set by IFrameStart/IFrameEnd animation events; inside it the hit equation always returns Dodged, outside it the roll gives no protection. Whether an attack connects is deterministic; probability is only used for damage variance and crits.
- The player's swing hits the lock-on target, or the nearest target in range and arc when not locked on (HitResolver.NearestInReach). One target per swing.
- Hit equation order (HitResolver): out of reach -> i-frames (Dodged) -> defender's Guard active and attacker inside blockHalfAngle (Blocked) -> Hit. A blocked hit deals damage × (1 - blockReduction) with no crit, costs the defender AttackData.blockStaminaCost, and does no poise damage; if that takes stamina below 0 it's GuardBroken (a timed stagger, Guard.guardBreakTime).
- Blocking is a held state read from input every frame (not queued): Locomotion <-> Blocking while held, walk speed, stamina regen × Guard.regenMultiplier. Attack and dodge can start from a block.
- Healing (HealFlask): starts from Locomotion only, refused with 0 charges or 0 stamina. The charge and stamina are spent on entry; health is restored by the HealApply event, once; a poise break before it loses the charge. Walk speed while healing. The clip is a placeholder (PowerUp).
- Enemies take turns (EnemyBrain.IsMyTurn, checked in Reposition): nobody starts an attack while another enemy is swinging or within EnemyConfig.groupAttackGap after it. Retaliation ignores it.
- Enemies notice the player by sight (view cone + line of sight) or hearing: inside PlayerNoise.Radius, which depends on how fast the player moves (walking is quiet enough to sneak).
- Player combat uses a finite state machine with a FIFO event queue (Queue<T>). Events that arrive in a state that can't handle them stay queued; stale events expire after bufferTime (0.5 s).
- The player's swing ends at the AttackRecover event (0.95 s into Attack_Slash, the animator leaves the state there too), so a buffered attack or dodge chains from it; the player ignores AttackEnd. Enemies end at AttackEnd and ignore AttackRecover (the clip is shared).
- Each swing plays at a speed rolled from AttackData.speedMin/Max (keep the range narrow, about ±10% around its middle; the player's slash is 1.3-1.4, so it lands in about 0.47 s) through the AttackSpeed state multiplier. AttackHit, AttackRecover, AttackEnd, the wind-up glow and the enemy Recover time all scale with it. The dodge roll always plays at 1x so the i-frame window never changes.
- Use flags to prevent double-processing (e.g. a swing resolves its hit only once).
- Game loop (Level/GameLoop): resting at a Checkpoint (Interact, Locomotion only) refills health, stamina and heal charges and sets the respawn point, but does NOT reset enemies. Death shows the YOU DIED screen (UI/DeathScreen) for deathScreenTime, then respawns at the last checkpoint (or the level start) refilled, with every active EnemyBrain reset to spawn (ResetToSpawn). Enemies stop fighting a dead player and walk home.
- Boss (The Hollow Warden, Prefabs/Enemies/Boss: an Enemy B variant at BossSpawn): a regular EnemyBrain whose config is a BossConfig (EnemyConfig + phaseThreshold, phase2Attacks, phase 2 attack-speed/recover/move multipliers). It waits until Level/BossFight engages it (ArenaEntry: door shuts and locks until the fight ends, boss bar shows), never leashes or goes home, and at the threshold plays PhaseTransition (a sword flourish, Idle_SwordSwing, unstaggerable, still takes damage, ends on the clip's HealEnd event) into phase 2 (adds the JumpSlam360 leap, whose code lunge stops at minDistance from the target). A player respawn resets it and reopens the door; its death opens the door and shows UI/VictoryScreen after BossFight.victoryDelay. Attack ids in EnemyA.controller: 0 slash, 1 heavy, 2 sweep, 3 leap.
- Reactions (Hit, Dodge, Attack, GuardBreak, BlockHit) are Animator Triggers with Any State transitions ("Can Transition To Self" off, except the player's Attack). The player's Attack exit and Locomotion/Strafe transitions have Interruption Source set to Next State, and with the self transition that lets a chained attack or dodge start at once instead of after the blend (0.25-0.37 s). Held states (IsBlocking, IsHealing) are bools. Only the FSM sets them.

## Characters and balance
- Models: Art/Characters/Wanderer (player), HollowSoldier (Enemy A), Bulwark (Enemy B), HollowWarden (boss), about 45-51k triangles, with a baked 2048 px albedo, normal and mask map (metallic R, occlusion G, smoothness A) shared by the body and its weapons. The .blend is in each folder's Source~ (Unity ignores it); the scripts that generated them were removed on purpose. Each is skinned to the same mixamorig skeleton and sits on the prefab as the "Body" SkinnedMeshRenderer; weapons and the shield are the "Model" child of the old greybox sockets. The original mesh and greybox parts are still there, switched off. Keep bone names, rest pose and one material per character when re-exporting.
- Character materials need the _EMISSION keyword on, otherwise the wind-up glow and shield flash are set but never drawn.
- Impact effects: HitResolver.Landed (static event) fires on every hit or block. ImpactFeedback on the player listens and does hit-stop, camera shake (Cinemachine impulse, listener on both cameras), sparks and sound; the values are on the Player prefab. Hit-stop sets timeScale to 0.02, never 0, because GamePause owns 0. SwingAudio plays the whoosh on AttackHit, EnemyWindUpCue plays the wind-up sound.
- Docs/MTDW-Balance.xlsx holds the balance maths (damage, timing, stamina). Change a value there first, then in the asset or prefab, and keep both the same. Clip event times are in it too, so update it after a clip swap.

## Code conventions
- Scripts live in Assets/Project/Scripts/<Feature>/
- Public fields are fine for inspector settings and references; keep internal runtime state private
- [SerializeField] private only when a value must be in the inspector but other scripts shouldn't touch it (rare)
- No [Tooltip]s. Use [Header] sparingly, only on longer components
- Short, plain // comments where something isn't obvious (units, gotchas). No XML <summary> docs
- Keep code simple and direct; don't add defensive null checks/fallbacks for references that are set up in the scene
- Separate input reading from gameplay logic; keep MonoBehaviours small and single-purpose

## Boundaries
- Don't modify anything outside Assets/Project/ without asking (no Packages/, ProjectSettings/)
- Don't install packages, delete, or rename assets/scenes without asking
- Before changing scenes or prefabs, say what you'll change
- After code changes, check the Unity console for compile errors and fix them
- Work in small steps; summarise what you did after each one

## Tooling
- The open Unity Editor can be driven from the terminal with the Unity CLI: `unity command eval` (run editor C#), console read/clear, play mode, etc. Prefer it over hand-editing .unity/.prefab/.asset YAML.
- Scenes: MainMenu (built by MTDW → UI → Rebuild Main Menu Scene; the menu prefabs, VictoryScreen and BossHealthBar come from Rebuild Menu Prefabs), Playground (test bed for the first six tests) and Area01 (the grey-box level, built by MTDW → Level → Rebuild Area01 Grey Box from Scripts/Level/Editor/Area01Builder.cs; re-bake the NavMesh on Level after a rebuild). Playground and Area01 use Prefabs/Player/Player.prefab (a variant of Temp_Player.fbx): tune player values on the prefab, the scene instances only override their scene references (cameras, target group) and start position.
- Play-mode tests: MTDW → Tests → Run All (Editor code in Assets/Project/Tests/Editor, README there). Each test opens its own scene. Run them after combat, AI or level changes.
