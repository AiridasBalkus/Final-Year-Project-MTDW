> *"A slow, deliberate Souls-like where every attack is a warning and every mistake is your own."*

<img src="./media/title-image.png" style="width:6.01667in;height:6.01667in" alt="Mino The Dark Worlds: the Wanderer faces the Hollow Warden" />

> Name: Airidas Balkus
>
> Student ID: 20107228
>
> Course: BSc (Hons) Applied Computing in Game Development
>
> Supervisor: Giuseppe "Pino" De Francesco
>
> Submission Date: 01/01/2027

# Contents

- [Revision History](#revision-history)
- [Purpose of this Document](#purpose-of-this-document)
- [1. Basic Design Information](#1-basic-design-information)
  - [1.2 Target Platform](#12-target-platform)
  - [1.3 Tools and Third-Party Packages](#13-tools-and-third-party-packages)
- [2. Game Overview](#2-game-overview)
  - [2.1. Game Concept](#21-game-concept)
    - [2.1.1 High Concept](#211-high-concept)
    - [2.1.2 Design Goals](#212-design-goals)
    - [2.1.3 Aim and Objectives](#213-aim-and-objectives)
  - [2.2. Feature Set](#22-feature-set)
  - [2.3. Genre](#23-genre)
  - [2.4. Target Audience](#24-target-audience)
  - [2.5. Game Flow Summary](#25-game-flow-summary)
  - [2.6. Look and Feel](#26-look-and-feel)
  - [2.7. Project Scope](#27-project-scope)
- [3. Unique Selling Points](#3-unique-selling-points)
- [4. Gameplay and Mechanics](#4-gameplay-and-mechanics)
  - [4.1. Gameplay](#41-gameplay)
    - [4.1.1. Objectives](#411-objectives)
    - [4.1.2. Game Progression](#412-game-progression)
    - [4.1.3. Mission / Challenge Structure](#413-mission--challenge-structure)
    - [4.1.4. Play Flow](#414-play-flow)
    - [4.1.5. Player and Genre Expectations](#415-player-and-genre-expectations)
  - [4.2. Mechanics](#42-mechanics)
    - [4.2.1. Physics](#421-physics)
    - [4.2.2. Movement](#422-movement)
    - [4.2.3. Objects](#423-objects)
    - [4.2.4. Actions](#424-actions)
    - [4.2.5. Combat](#425-combat)
    - [4.2.6. Statistics System](#426-statistics-system)
    - [4.2.7. Economy](#427-economy)
    - [4.2.8. Difficulty](#428-difficulty)
  - [4.3. Screen Flow](#43-screen-flow)
    - [4.3.1. Screen Flow Chart](#431-screen-flow-chart)
    - [4.3.2. Screen Descriptions](#432-screen-descriptions)
  - [4.4. Game Options](#44-game-options)
  - [4.5. Replaying and Saving](#45-replaying-and-saving)
  - [4.6. Accessibility](#46-accessibility)
    - [4.6.1. Physical](#461-physical)
    - [4.6.2. Hearing](#462-hearing)
    - [4.6.3. Visual](#463-visual)
- [5. Story, Setting and Character](#5-story-setting-and-character)
  - [5.1 Story and Narrative](#51-story-and-narrative)
    - [5.1.1 Back Story](#511-back-story)
    - [5.1.2 Plot Elements](#512-plot-elements)
    - [5.1.3 Game Progression](#513-game-progression)
    - [5.1.4 Cut Scenes](#514-cut-scenes)
  - [5.2 Game World](#52-game-world)
    - [5.2.1 General Look and Feel of World](#521-general-look-and-feel-of-world)
    - [5.2.2 The Area](#522-the-area)
    - [5.2.3 Boss Room](#523-boss-room)
  - [5.3 Characters](#53-characters)
    - [5.3.1 Player Character](#531-player-character)
    - [5.3.2 Enemy A](#532-enemy-a)
    - [5.3.3 Enemy B](#533-enemy-b)
    - [5.3.4 Boss](#534-boss)
- [6. Levels](#6-levels)
  - [6.1 Level 1 – The Area](#61-level-1---the-area)
    - [6.1.1 Synopsis](#611-synopsis)
    - [6.1.2 Introductory Material](#612-introductory-material)
    - [6.1.3 Objectives](#613-objectives)
    - [6.1.4 Map](#614-map)
    - [6.1.5 Critical Path](#615-critical-path)
    - [6.1.6 Encounters](#616-encounters)
    - [6.1.7 Level Walkthrough](#617-level-walkthrough)
    - [6.1.8 Closing Material](#618-closing-material)
  - [6.2 Training Level](#62-training-level)
- [7. Interface](#7-interface)
  - [7.1 Visual System](#71-visual-system)
    - [7.1.1 HUD](#711-hud)
    - [7.1.2 Menus](#712-menus)
    - [7.1.3 Rendering System](#713-rendering-system)
    - [7.1.4 Camera](#714-camera)
    - [7.1.4.1 Positioning](#7141-positioning)
    - [7.1.4.2 Collision Handling](#7142-collision-handling)
    - [7.1.5 Lighting Models](#715-lighting-models)
  - [7.2 Control System](#72-control-system)
  - [7.3 Audio](#73-audio)
  - [7.4 Music](#74-music)
  - [7.5 Sound Effects](#75-sound-effects)
  - [7.6 Help System](#76-help-system)
- [8. Artificial Intelligence](#8-artificial-intelligence)
  - [8.1 Enemy AI](#81-enemy-ai)
    - [8.1.1 Architecture](#811-architecture)
    - [8.1.2 States and Transitions](#812-states-and-transitions)
    - [8.1.3 Attack Selection](#813-attack-selection)
    - [8.1.4 Group Coordination](#814-group-coordination)
  - [8.2 Boss AI](#82-boss-ai)
  - [8.3 Support AI](#83-support-ai)
    - [8.3.1 Player and Collision Detection](#831-player-and-collision-detection)
    - [8.3.2 Pathfinding](#832-pathfinding)
- [9. Technical](#9-technical)
  - [9.1 Target Hardware](#91-target-hardware)
  - [9.2 Development Hardware and Software](#92-development-hardware-and-software)
  - [9.3 Development Procedures and Standards](#93-development-procedures-and-standards)
  - [9.4 Game Engine](#94-game-engine)
  - [9.5 Scripting Language](#95-scripting-language)
  - [9.6 AI-Assisted Development](#96-ai-assisted-development)
- [10. Game Art](#10-game-art)
  - [10.1 Concept Art](#101-concept-art)
  - [10.2 Style Guides](#102-style-guides)
  - [10.3 Characters](#103-characters)
  - [10.4 Environments](#104-environments)
  - [10.5 Equipment](#105-equipment)
  - [10.6 Miscellaneous](#106-miscellaneous)
- [11. Project Management](#11-project-management)
  - [11.1 Project Methodology](#111-project-methodology)
  - [11.2 Detailed Schedule](#112-detailed-schedule)
  - [11.3 Schedule Management](#113-schedule-management)
  - [11.4 Version Control](#114-version-control)
  - [11.5 Risk Analysis](#115-risk-analysis)
  - [11.6 Test Plan](#116-test-plan)
    - [11.6.1 Functional Testing](#1161-functional-testing)
    - [11.6.2 Playtesting and Evaluation](#1162-playtesting-and-evaluation)
    - [11.6.3 Performance Testing](#1163-performance-testing)
  - [11.7 Semester 1 Reflection](#117-semester-1-reflection)
- [12. Appendices](#12-appendices)
  - [12.1. Credits](#121-credits)
    - [12.1.1 Images](#1211-images)
    - [12.1.2 Models](#1212-models)
    - [12.1.3 Animations](#1213-animations)
    - [12.1.4 Audio](#1214-audio)
    - [12.1.5 Other](#1215-other)
    - [12.1.6 Asset Sources](#1216-asset-sources)
  - [12.2. Academic References](#122-academic-references)
  - [12.3. Project Logs](#123-project-logs)

# Revision History


| Date       | Version | Description                                                                                                                                                                                                                                                         | Author         |
| ---------- | ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------- |
| 15/10/2026 | 0.1     | Template created from the university GDD outline and supervisor template.                                                                                                                                                                                           | Airidas Balkus |
| 15/10/2026 | 0.2     | Some Content Added from my FYP Plan v2, with feedback from the supervisor, scoped reduced, hour budget corrected, engine version corrected, evaluation plan added, references added, AI Usage logged.                                                               | Airidas Balkus |
| 21/10/2026 | 0.3     | Sprint 1: Implementation documented, movement, camera and lock-on, controls, footstep audio and combat model (event-driven state machine with FIFO event queue)                                                                                                     | Airidas Balkus |
| 12/11/2026 | 0.4     | Sprint 2: code-driven movement (supervisor feedback), stats and damage formula, stamina, poise and stagger, block, heal, Enemy A with the hierarchical FSM and perception, automated Play-mode tests. Movement, combat, AI, interface and testing sections written. | Airidas Balkus |
| 28/12/2026 | 0.5     | Sprints 3 and 4: Enemy B, boss, Area01, checkpoints, menus, balance, character models, impact effects and sound documented. Screenshots, references and credits added.                                                                                              | Airidas Balkus |
| 29/12/2026 | 0.6     | Documentation clean-up for Report 1 and interview. Player death animation and release candidate 2.                                                                                                                                                                  | Airidas Balkus |
| 30/12/2026 | 0.7     | Title page image, academic references, playtest schedule and semester 1 reflection added.                                                                                                                                                                           | Airidas Balkus |


# Purpose of this Document

This Game Design Document (GDD) outlines Mino - The Dark Worlds, a souls-like third person action RPG vertical slice created in Unity for a final-year project. The final output is the product: the playable slice and this document. The document is revised every sprint, and updates are logged in the revision history.

# 1. Basic Design Information

***Person responsible:*** Airidas Balkus

***Supervisor:*** Giuseppe "Pino" De Francesco

***Type of Development:*** Game - Final year project vertical slice

***Genre(s):*** Souls-like third-person action RPG

***Deliverables:*** Grey-box Demo, playable Demo, GDD, demo video

***File Repository:*** [https://github.com/AiridasBalkus/Final-Year-Project-MTDW](https://github.com/AiridasBalkus/Final-Year-Project-MTDW)

***Build versus buy approach:*** Mix of both. All gameplay systems (player controller, combat, stats, enemy AI, boss) are built in C#. Character and weapon models are made in Blender, animations and audio are sourced from free asset libraries (e.g. Mixamo). Further custom assets will be made in Blender in semester 2 if time allows.

## 1.2 Target Platform


| Platform     | Version       | Description                                                |
| ------------ | ------------- | ---------------------------------------------------------- |
| Windows (PC) | Windows 10/11 | Sole target platform, Keyboard and mouse and gamepad input |


## 1.3 Tools and Third-Party Packages


| Tool/ Package               | Version          | Licence/Royalty         | Purpose                                                                     |
| --------------------------- | ---------------- | ----------------------- | --------------------------------------------------------------------------- |
| Unity                       | 6.6 (6000.6.0f1) | Free                    | Game Engine                                                                 |
| Visual Studio               | 2026             | Free                    | C# Development                                                              |
| Git + GitHub (Git with LFS) | 2.55.0.windows.3 | Free                    | Version Control and repository hosting                                      |
| Trello                      | -                | Free Plan               | Sprint board and backlog                                                    |
| MarkdownEditor              | 1.0.0            | Free - Made myself      | Create nice looking markdown files with export capabilities to pdf and word |
| Microsoft Forms             | -                | Free - Student          | For playtest feedback (Questionnaires)                                      |
| Mixamo (Adobe)              | -                | Free for commercial use | Character animations and skeleton                                           |
| Blender                     | 5.3.1            | Free                    | Character and weapon models                                                 |
| AI Navigation               | 2.0.16           | Unity Package           | NavMesh pathfinding for enemies                                             |
| Cinemachine                 | 6.6.0            | Unity Package           | Camera work                                                                 |
| Input System                | 1.20.1           | Unity Package           | Keyboard/mouse and gamepad                                                  |
| ProBuilder                  | 6.1.3            | Unity Package           | Grey-box level geometry                                                     |
| Universal Render Pipeline   | 17.6.0           | Unity Package           | Rendering                                                                   |
| Unity UI (TextMesh Pro)     | 2.6.0            | Unity Package           | HUD and menus                                                               |


# 2. Game Overview

## 2.1. Game Concept

### 2.1.1 High Concept

A Souls-like combat slice of slow, deliberate combat in which every enemy attack is clearly telegraphed, and every player action costs stamina. Hits are resolved by range, angle and stats rather than physics collisions, while the timing of dodges and blocks remains down to player skill.

### 2.1.2 Design Goals

The design is built on three pillars, each expressed as a target player experience in the sense of the MDA framework [(Hunicke, LeBlanc and Zubek, 2004).](#122-academic-references) Each pillar has a rule the design must follow, and a measure used in the evaluation (see [Test Plan](#116-test-plan)).


| **Pillar**          | **Design rule**                                                                                                                                                                                                                                                                                                                            | **Measured by**                                                        |
| ------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ---------------------------------------------------------------------- |
| Satisfying impact   | Every successful hit produces immediate feedback, hit-stop, camera shake, hit reaction and audio are triggered on the same animation event that resolves the hit. Hit-stop, screen shake and sound are established ways to communicate the importance of a hit [(Pichlmair and Johansen, 2022)](#122-academic-references).                 | Questionnaire items on hit impact; GEQ positive affect                 |
| Fair and readable   | Every enemy attack has a visual and audio wind-up. Randomness affects how much damage a hit deals, never whether a correctly timed dodge or block succeeds. This follows the GameFlow criteria that players should receive immediate feedback and feel in control of their actions [(Sweetser and Wyeth, 2005)](#122-academic-references). | Questionnaire items on readability and fairness; GEQ tension/annoyance |
| Weighted commitment | Attacks, dodges, blocks and heals all cost stamina and have a recovery window. No action is risk-free.                                                                                                                                                                                                                                     | Questionnaire items on stamina; observed deaths from stamina depletion |


**Current build:** hit-stop, camera shake, sparks and hit audio trigger on every landed or blocked hit. Wind-ups have a visual glow and a sound.

### 2.1.3 Aim and Objectives

**Aim:** to build a combat slice that feels satisfying and fair, where hits are worked out from range, angle and stats instead of physics collisions.


| **Objective**                                                                                                         | **Status**                  |
| --------------------------------------------------------------------------------------------------------------------- | --------------------------- |
| 1. Build a stat-based combat system with animation-event hit resolution, using range and angle checks.                | Built                       |
| 2. Build a responsive player controller with lock-on, dodge with invincibility frames, blocking, stamina and healing. | Built                       |
| 3. Build a modular, data-driven enemy AI framework, and create two enemy types mostly through configuration.          | Built                       |
| 4. Implement a two-phase boss battle.                                                                                 | Built                       |
| 5. Design a small level that introduces mechanics in order, with checkpoints.                                         | Built as grey box           |
| 6. Evaluate the slice with 10-20 minute playtests and a questionnaire.                                                | Semester 2 (see 11.6.2)     |
| 7. Deliver a playable grey-box demo.                                                                                  | Built (release candidate 2) |


## 2.2. Feature Set


| **Feature**                                                                                         | **Priority**                  | **Status**                                                    |
| --------------------------------------------------------------------------------------------------- | ----------------------------- | ------------------------------------------------------------- |
| Third-person player controller: move, sprint, lock-on, dodge with invincibility frames, block, heal | Core                          | Built                                                         |
| Stat-based combat with animation-event hit resolution (range and angle checks)                      | Core                          | Built                                                         |
| Stamina and poise/stagger systems                                                                   | Core                          | Built                                                         |
| Data-driven hierarchical FSM enemy AI framework                                                     | Core                          | Built                                                         |
| Two regular enemy types built mostly through configuration                                          | Core                          | Built                                                         |
| Two-phase boss                                                                                      | Core                          | Built                                                         |
| One area plus a boss room, with a checkpoint and enemy reset on death                               | Core                          | Built                                                         |
| HUD, main menu, pause, death and victory screens                                                    | Core                          | Built                                                         |
| Stat upgrades and loot                                                                              | Stretch - only if time allows | Not built                                                     |
| Shortcut back to the hub checkpoint                                                                 | Stretch                       | Not built                                                     |
| Attack token system for groups                                                                      | Stretch                       | Built in a simple form (see 8.1.4)                            |
| Custom Blender assets, extra weapons                                                                | Stretch                       | Characters and weapons built (placeholders); no extra weapons |


## 2.3. Genre

Third-person action RPG, Souls-like (in the lineage of FromSoftware's Dark Souls series).

## 2.4. Target Audience

Players who enjoy challenging action games, in particular players familiar with Souls-like titles, on Windows PC with keyboard and mouse or gamepad. Target rating: PEGI 16. All playtest participants are students or adults aged 18 or over (see [Test Plan](#116-test-plan)).

## 2.5. Game Flow Summary

This is the current Game Flow - Main Menu into New Game into start room into first checkpoint into combat segments into pre-boss room with a second checkpoint into boss room into victory screen into Main Menu. On death the death screen is shown, and the player respawns at the last checkpoint with enemies reset. The pause menu is available at any time during gameplay, except over the death and victory screens.

## 2.6. Look and Feel

Dark fantasy with heavy, desaturated tones and warm accents. Two reference directions are under consideration; I will decide on this after I get some initial feedback on the current demo build. Direction A is a lighter, painterly palette dominated by off-white, grey, coral/orange and maroon. Direction B is a typical dark Souls-like palette of near-black stone lit by warm torchlight with cold blue highlights. The slice remains grey box until semester 2, the final direction is chosen before the art pass.

<img src="./media/image3.png" style="width:5.2in;height:2.74444in" />

> Figure 1 - Reference direction A [(source: ArtStation.com).](#1211-images)

<img src="./media/image4.png" style="width:4.4in;height:1.50972in" />

> Figure 1.1 - Palette extracted from direction A.
>
> <img src="./media/image5.png" style="width:3in;height:2.975in" />
>
> Figure 2 - Reference direction B [(source: ArtStation.com)](#1211-images).

<img src="./media/image6.png" style="width:3in;height:2.52361in" />

> Figure 2.1 - Palette for direction B

## 2.7. Project Scope


| **Item**            | **Quantity**  | **Notes**                                                        |
| ------------------- | ------------- | ---------------------------------------------------------------- |
| Areas               | 1 + boss room | Start, checkpoint and combat rooms within one area               |
| Player characters   | 1             | Characters are currently placeholders - I'll remodel them myself |
| Weapons             | 1             | Placeholders for demo                                            |
| Regular enemy types | 2             | Built on one shared HFSM framework                               |
| Bosses              | 1             | Two phases                                                       |
| NPCs                | 0             | Optional                                                         |
| Checkpoints         | 2             | One after the start room, one before the boss room               |
| Player stats        | 5             | Vitality, Endurance, Strength, Precision, Poise                  |
| Stat upgrades       | -             | Stretch - only if time allows                                    |


# 3. Unique Selling Points

Mino The Dark Worlds is a Souls-like game designed around balanced difficulty. Its separate mechanics appear in other games; however, this game's distinction lies in combining them so players can understand and learn from each hit they take. 

- **Skill determines hits, not luck.** A well-timed dodge never fails. Chance only affects the damage a hit causes, unlike other RPGs where a dice roll may determine whether an attack connects.  *Demo: evading and then receiving attacks from Enemy A in the starting room (see 4.2.5)*
- **Every attack gives a warning.** Every enemy, including the boss, uses the same orange glow and sound before an attack, while some Souls-likes reserve the distinct warnings for special moves. *Demo: the same cue on Enemy A, Enemy B and the boss (see 8.1.2).*
- **Group battles remain easy to read.** Enemies grouped together take turns to attack, so the player is challenged by positioning and stamina rather than many hits landing all at once. *Demo: Three Enemy A in the hall (see 8.1.4).*
- **Button mashing is punished.** Hitting Enemy B or the boss three times in quick succession triggers an immediate counterattack. This in turn teaches the player the benefits of attacking in short bursts. *Demo: mashing Enemy B in the corridor, then attacking twice and backing off (see 5.3.3.2)*



# 4. Gameplay and Mechanics

## 4.1. Gameplay

### 4.1.1. Objectives

Spawn in, fight through the area, open the boss door and defeat The Hollow Warden. There are no side objectives.

### 4.1.2. Game Progression

Progress is through the level only. The player starts with every ability, and stats, weapon and heal charges do not change during the game. Stat upgrades and loot are stretch features and are not built.

### 4.1.3. Mission / Challenge Structure

Each combat room adds one new challenge:


| **Room**   | **Challenge**                                                       |
| ---------- | ------------------------------------------------------------------- |
| Start room | One Enemy A                                                         |
| Corridor   | Enemy B: high poise, hyper armour and retaliation in a narrow space |
| Hall       | Three Enemy A at once, taking turns to attack (see 8.1.4)           |
| Boss room  | The Hollow Warden, in two phases                                    |


### 4.1.4. Play Flow

In a fight the player locks on, waits for a wind-up, then dodges, blocks or moves out of reach, and attacks during the enemy's recovery, the player can also attack while not being locked on. Stamina limits how many of these actions fit together, and heals are used between attacks. Resting at a checkpoint refills health, stamina and heal charges. Dying returns the player to the last checkpoint and brings the enemies back.

<img src="./media/combat.png" style="width:6in" />

> Figure 3 - A group fight in the hall, with the HUD in the top-left.

### 4.1.5. Player and Genre Expectations

Players who know the genre will find the features they expect: lock-on, a stamina bar, a dodge roll with invincibility frames, blocking, limited heals that refill at checkpoints, and a boss with its own health bar.

Some things differ from a typical Souls-like. Resting does not bring beaten enemies back, only dying does. There is no currency to lose on death and no levelling. Poise and stagger are used, but there are no parries, backstabs or ranged attacks.

## 4.2. Mechanics

### 4.2.1. Physics

Physics is only used for character collision with the level (CharacterController) and for line-of-sight checks (lock-on and enemy sight). Combat uses no colliders, and checkpoints, the boss door and the arena entry use distance or position checks instead of trigger colliders.

### 4.2.2. Movement

#### 4.2.2.1. General Movement

Movement is driven by code. Speeds are set in metres per second in a data asset (Player\_Movement) and the character is moved through Unity's CharacterController, which handles collision with the level. The first version used root motion, so the animation clips decided how far the character moved. This gave me little control, so after feedback from my supervisor I made speed a design value. It also lets different characters move at different speeds.


| **Gait**           | **Input**                            | **Speed** |
| ------------------ | ------------------------------------ | --------- |
| Walk               | Stick pushed less than halfway       | 1.35 m/s  |
| Run                | Full stick, or any keyboard movement | 3.5 m/s   |
| Sprint             | Sprint held while moving             | 5.0 m/s   |
| Strafe (locked on) | Any input while locked on            | 3.0 m/s   |


**No foot sliding.** Every locomotion clip's real speed was measured in Play mode, because Unity's own estimate was wrong for the run clip (2.89 m/s reported, 3.72 m/s real). The blend trees use these measured speeds and are fed the character's actual velocity. Where no blend of clips matches the speed, a playback multiplier speeds the clips up or slows them down. The automated tests measure clip speed against actual speed at 1.00-1.07 for every gait.

**Turning.** Input is camera-relative. Without lock-on, the character always moves the way it faces and slows down into sharp turns, so turning around while sprinting plants and turns instead of sliding sideways.

#### 4.2.2.2. Other Movement

**Lock-on strafing.** While locked on, the character faces the target and can move in any direction at 3.0 m/s, using a strafe clip for every direction.

**Dodge roll.** The roll goes in the direction of the input (or straight ahead without input) and travels 3.13 m in a straight line. The clip supplies the shape of the movement and data supplies the amount: only the clip's forward motion is kept, which removes its sideways drift, and it is scaled by dodgeDistanceScale. The roll always plays at normal speed, so its invincibility window never changes (see 4.2.5.3).

**Enemies** use the same code-driven approach, and each enemy rolls its own speeds when it spawns (see 8.3.2).

### 4.2.3. Objects

The player can use an object with Interact when standing close enough to it and in the Locomotion state, so not while attacking, dodging, blocking or healing. A prompt is shown while an object is in range.


| **Object** | **Prompt** | **Range** | **Effect**                                                                                  |
| ---------- | ---------- | --------- | ------------------------------------------------------------------------------------------- |
| Checkpoint | Rest       | 2 m       | Refills health, stamina and heal charges and sets the respawn point. Enemies are not reset. |
| Boss door  | Open       | 2.5 m     | Slides up and opens the way to the boss room (see 5.2.3).                                   |


### 4.2.4. Actions


| **Action**   | **Stamina cost**                                                     | **Can start from**          |
| ------------ | -------------------------------------------------------------------- | --------------------------- |
| Attack       | 25                                                                   | Locomotion, Blocking        |
| Dodge        | 15                                                                   | Locomotion, Blocking        |
| Block (hold) | None to hold; each blocked hit costs the attack's block stamina cost | Locomotion                  |
| Heal         | 15 and one charge                                                    | Locomotion                  |
| Interact     | None                                                                 | Locomotion                  |
| Sprint       | None                                                                 | Locomotion, without lock-on |


The bindings are listed in 7.2.

### 4.2.5. Combat

#### 4.2.5.1. Combat Model

Combat uses no colliders or physics hitboxes. Every outcome is computed by code triggered by animation events. An animation event is placed at a specific frame of a clip that triggers a computation, and a state machine decides whether that computation is allowed to run.

**Hit resolution:** When an attack reaches its impact frame, an AttackHit event asks the attacker's HitResolver to resolve that swing against its target. The checks run in this order:


| **Step** | **Check**                                                                                        | **Result**                                                                         |
| -------- | ------------------------------------------------------------------------------------------------ | ---------------------------------------------------------------------------------- |
| 1        | Has this swing already been resolved? (hitResolved flag, cleared when a swing starts)            | Ignored. A swing can never hit twice                                               |
| 2        | Is the target within the attack's range and inside its reach (the arc in front of the attacker)? | If not: out of reach, no effect                                                    |
| 3        | Is the target inside its dodge invincibility window?                                             | Dodged, always, with no random roll.                                               |
| 4        | Is the target blocking, with the attacker inside its guard arc?                                  | Blocked: reduced damage and a stamina cost. Guard broken if stamina falls below 0. |
| 5        | Otherwise                                                                                        | Hit: Damage is applied                                                             |


Whether an attack connects is deterministic. Probability only affects how much damage a hit deals, and not whether a correctly timed dodge works, as seen in the [Fair and Readable Pillar](#212-design-goals)

**Player Combat State Machine:** The player's combat system uses a finite state machine with eight states. Attacks and dodges can only start from the "Locomotion" and "Blocking" states, a hit that breaks poise interrupts every state except HitReact and Dead, and each reaction returns through the end event on its clip, except GuardBroken, which ends on a timer.


| **State**   | **Entered when**                                             | **Left when**                                                                 |
| ----------- | ------------------------------------------------------------ | ----------------------------------------------------------------------------- |
| Locomotion  | Play starts, or an action or reaction finishes               | Attack, Dodge, Block or Heal pressed; a hit breaks poise                      |
| Blocking    | Block held in Locomotion                                     | Block released; Attack or Dodge pressed; the guard breaks; a hit breaks poise |
| Attacking   | Attack pressed in Locomotion or Blocking                     | AttackRecover event; a hit breaks poise                                       |
| Dodging     | Dodge pressed in Locomotion or Blocking                      | DodgeEnd event; a hit breaks poise outside the invincibility window           |
| Healing     | Heal pressed in Locomotion with a charge left                | HealEnd event; a hit breaks poise                                             |
| HitReact    | A hit breaks poise (from any state except HitReact and Dead) | HitReactEnd event                                                             |
| GuardBroken | A blocked hit takes stamina below 0                          | 1.5 s timer; a hit breaks poise                                               |
| Dead        | Health reaches 0                                             | Respawn                                                                       |


<img src="./media/player-states.png" style="width:6in" />

> Figure 4 - The player's combat states and what moves between them.

**Event queue.** Every input and combat event (AttackPressed, DodgePressed, HealPressed, HitReceived, BlockHit, GuardBreak and AnimationFinished) is added to one first-in, first-out queue with a timestamp, using C#'s Queue&lt;T&gt;. Only the state machine reads the queue and only it sets the Animator's Attack, Dodge, Hit, BlockHit, GuardBreak and Die triggers. Each frame the queue is processed once, in order. An event older than 0.5 s is dropped. An event the current state can handle is processed, which may change the state. Any other event is put back in its original order to wait. Because a single state machine handles one event at a time, two events can never act on the player at once, which removes race conditions such as a hit and an attack setting animation triggers in the same frame.

**Input buffering.** The queue means when an input is pressed at the wrong moment it is not lost. An attack pressed just before the current swing ends waits in the queue and plays straight after it, instead of being ignored or cancelling the swing. A press made too early still expires, so the player cannot queue up a long chain of attacks. Processing strictly from the front of the queue was tried first and deadlocked: a waiting attack press sat at the front and blocked the swing's own AnimationFinished event behind it, so the swing could never end and the press expired. Letting each event be checked in order, with waiting events put back, fixed this.

**Flags.** Flags stop events being processed twice or at the wrong time:


| **Flag / rule**  | **Purpose**                                                                                                                                                                                   |
| ---------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| hitResolved      | Set on a swing's first resolve and cleared when the next swing starts, so one swing only hits once.                                                                                           |
| Invincible       | Open between IFrameStart and IFrameEnd, set only by the state machine. Any state change closes it, so a dodge interrupted before IFrameEnd cannot leave the player invincible.                |
| Stale end events | An AnimationFinished event whose state no longer matches the current one is discarded, because a clip that is blending out can still fire its End event after the state machine has moved on. |
| Trigger reset    | Entering a state resets the other triggers before setting its own, so no old trigger stays armed and fires later.                                                                             |
| Death            | The Died event moves straight to Dead, clears the queue and closes the invincibility window, so no buffered input plays after death.                                                          |


#### 4.2.5.2. Attacks

Each attack is a data asset (AttackData) holding its range, arc, damage multiplier, stamina cost, poise damage, block stamina cost, lunge and speed range. Balancing is done per move rather than per weapon. The damage, timing and stamina calculations are in the balance spreadsheet, [MTDW-Balance.xlsx](MTDW-Balance.xlsx).


| **Attack**              | **Range / arc** | **Multiplier** | **Stamina** | **Poise damage** | **Speed range** |
| ----------------------- | --------------- | -------------- | ----------- | ---------------- | --------------- |
| Player slash            | 2.5 m / +/-60°  | x1.0           | 25          | 10               | 1.3-1.4         |
| Enemy A slash and heavy | see 5.3.2.2     | -              | from config | -                | 0.9-1.1         |


**Targeting.** The player's slash resolves against the lock-on target, or against the nearest enemy inside the attack's range and arc when not locked on. Each swing hits one target.

**Chaining.** The slash lands about 0.47 s after the press and the player can act again after about 0.70 s. An attack or dodge pressed during the swing is buffered and starts at that point.

**Lunge.** Attacks move the same way as the dodge: a clip with forward motion keeps it, scaled by lungeScale. For clips without any motion, a code lunge adds a distance and a curve over part of the swing. The player's slash lunges 0.5 m and stops 1.2 m from the target, so it closes the gap without pushing into the enemy.

**Speed variation.** Every swing rolls a playback speed from its range, so attacks are not all identically timed. The hit event, end, wind-up and recovery all scale with the rolled speed, so the attack stays readable and learnable; measured hit timing is within 0.005 s of the expected time. Speed only changes *when* a hit happens, never *whether* it lands.

#### 4.2.5.3. Defence and Stamina

**Dodge.** The roll costs 15 stamina and carries two animation events, IFrameStart and IFrameEnd, which open an invincibility window from 5% to 67% of the clip (about 0.52 s of the 0.83 s roll). While the window is open the hit equation always returns Dodged; during the roll's start-up and recovery it gives no protection, so timing matters. In testing, 10 of 10 hits inside the window were dodged and 10 of 10 outside it landed.

**Block.** Holding block raises the shield. The player moves at walk speed, and an upper-body animation layer holds the guard pose while the legs keep walking. A hit from an attacker within +/-60° in front is Blocked: the player takes 20% of the damage, pays the attack's block stamina cost and takes no poise damage. Blocking from behind does not work. Stamina regenerates at 0.3x speed while blocking.

**Guard break.** If a blocked hit takes stamina below 0, the guard breaks and the player is staggered for 1.5 s, with a red flash (a normal block flashes white).

**Heal.** The player has 3 heal charges, shown as pips on the HUD. A heal costs 15 stamina and restores 40 health at a HealApply animation event about 0.9 s in. The charge is spent when the heal starts, so if a poise break interrupts the heal before HealApply, the charge is lost. The player moves at walk speed while healing, and a heal is refused with no charges or no stamina. Charges refill at checkpoints and on respawn.

**Stamina.** Attacking, dodging, blocking hits and healing all cost stamina. An action can start with any stamina above 0, so one action can take it negative; at 0 or below, actions are refused. Stamina regenerates at 30 per second, starting 0.6 seconds after the current attack or dodge ends; regeneration is paused while an action is in progress.

#### 4.2.5.4. Damage Calculation

*Damage = WeaponBase x AttackMultiplier x (1 + Strength x k) x 100 / (100 + Defence) x Variance x Crit*


| **Term**              | **Meaning**                                                                                 |
| --------------------- | ------------------------------------------------------------------------------------------- |
| WeaponBase            | The weapon's base damage (sword: 20).                                                       |
| AttackMultiplier      | The move's multiplier from its AttackData (slash: x1.0).                                    |
| (1 + Strength x k)    | Strength scaling, with k = 0.03 (see 4.2.6).                                                |
| 100 / (100 + Defence) | Diminishing returns: 100 Defence halves damage, and Defence never makes a character immune. |
| Variance              | Random value between 0.9 and 1.1.                                                           |
| Crit                  | x1.5 when the crit roll succeeds, otherwise x1. Crit chance comes from Precision.           |


The result is rounded with a minimum of 1. At default stats (Strength 10, Defence 5) the player's slash deals about 25 damage, so the test dummy usually dies in 4 or 5 hits. Every hit logs each term of the formula so the numbers can be checked by hand.

#### 4.2.5.5. Hit Reactions and Poise

Every character has a hidden poise value: max poise = base + 0.8 x Poise stat, so the player has 8 at default stats. Each hit that lands reduces poise by the attack's poise damage. Only a hit that breaks poise interrupts: the player goes into HitReact (see 4.2.5.1), and an enemy is staggered, which cancels any wind-up in progress. A hit that does not break poise deals damage without interrupting. Poise snaps back to full after 3 seconds without poise damage (8 seconds for Enemy B and the boss), and also resets when it breaks. Nothing in poise is random.

At default stats one enemy hit staggers the player, while Enemy A staggers on the third player slash. Some heavy enemy attacks have hyper armour: a poise break during the attack does not stagger the enemy, but the damage still applies. Enemy B's heavy and the boss's heavy and leap have it.

#### 4.2.5.6. Death and Respawn

When the player's health reaches 0, the Died event moves the state machine straight to Dead and clears the event queue, so no buffered input plays after death. The player falls backward and stays down until the respawn. When an enemy dies, its body falls (Enemy A backward, Enemy B and the boss forward) and its lock-on target is disabled, so the player's lock-on drops automatically. The death screen is shown for 3 seconds, then the player respawns at the last checkpoint (or the level start) with health, stamina and heal charges refilled. Every enemy is reset to its spawn point, including the boss unless it has been beaten.

### 4.2.6. Statistics System

Each stat ranges from 10 to 20. The derived values are linear, base + per point x stat, with both numbers tunable in the inspector:


| **Stat**  | **Effect**                               | **At 10** | **At 20** |
| --------- | ---------------------------------------- | --------- | --------- |
| Vitality  | Max health = 50 + 5 x Vitality           | 100       | 150       |
| Endurance | Max stamina = 50 + 5 x Endurance         | 100       | 150       |
| Strength  | Damage term 1 + Strength x k             | x1.3      | x1.6      |
| Precision | Crit chance = 1% x Precision (crit x1.5) | 10%       | 20%       |
| Poise     | Max poise = base + 0.8 x Poise           | 8         | 16        |


**Strength constant k = 0.03.** Strength starts at 10, so a base character already deals x1.3 damage and maximum Strength deals x1.6. Each point above the minimum adds 3 percentage points, so k sets how much investing in Strength matters. It was chosen so that maxing Strength gives about 23% more damage than the base (1.6 / 1.3).

### 4.2.7. Economy

There is no economy: no currency, loot or shops. The only limited resource is the heal, with 3 charges that refill at a checkpoint or on respawn.

### 4.2.8. Difficulty

There is one fixed difficulty and no difficulty setting. Hits needed on average, at default stats:


| **Opponent**      | **Player slashes to defeat it** | **Hits to defeat the player from full health** |
| ----------------- | ------------------------------- | ---------------------------------------------- |
| Enemy A           | 4                               | Slash 6, heavy 4                               |
| Enemy B           | 9                               | Sweep 5, heavy 3                               |
| The Hollow Warden | 29                              | Slash 4, sweep 4, heavy 3, leap 3              |


The player's column includes the average effect of crits; the enemies' column leaves crits out. The calculations are in [MTDW-Balance.xlsx](MTDW-Balance.xlsx).

**Changes after the first playtest.** Fighting several enemies at once was too hard because the player's attack took too long. The slash now lands after 0.47 s instead of 0.63 s, chained slashes are about 0.7 s apart instead of about 1.2 s, and enemies take turns to attack (see 8.1.4). About 0.25 s of the old delay was a fault: the animator finished blending out of one swing before it could start the next.

## 4.3. Screen Flow

### 4.3.1. Screen Flow Chart


| **From**       | **To**                     | **Trigger**             |
| -------------- | -------------------------- | ----------------------- |
| Main Menu      | Gameplay                   | New Game                |
| Main Menu      | Controls panel             | Controls (Back returns) |
| Main Menu      | Desktop                    | Quit                    |
| Gameplay       | Pause                      | Esc / Start             |
| Pause          | Gameplay                   | Resume, or Esc / Start  |
| Pause          | Gameplay (last checkpoint) | Restart from Checkpoint |
| Pause          | Controls panel             | Controls (Back returns) |
| Pause          | Main Menu                  | Quit to Main Menu       |
| Pause          | Desktop                    | Quit Game               |
| Gameplay       | Death Screen               | Player health reaches 0 |
| Death Screen   | Gameplay (last checkpoint) | Automatic after 3 s     |
| Gameplay       | Victory Screen             | 2 s after the boss dies |
| Victory Screen | Main Menu                  | Return to Main Menu     |
| Victory Screen | Desktop                    | Quit                    |


### 4.3.2. Screen Descriptions

#### 4.3.2.1. Main Menu Screen

Shows the game title with New Game, Controls and Quit. New Game loads Area01.

#### 4.3.2.2. Options Screen

There is no options screen in the current build. The main menu and pause menu open a Controls panel instead, which lists every action with its keyboard and mouse and gamepad bindings, read from the Input Actions asset.

#### 4.3.2.3. Gameplay / HUD Screen

Shows the HUD (see 7.1.1), an interact prompt when an object is in range, and the boss health bar during the boss fight.

#### 4.3.2.4. Pause Screen

Freezes the game and shows Resume, Restart from Checkpoint, Controls, Quit to Main Menu and Quit Game. Gameplay input is ignored while paused.

#### 4.3.2.5. Death Screen

A dark overlay with "YOU DIED" fades in over 0.8 s. After 3 s the player respawns at the last checkpoint. It has no buttons.

#### 4.3.2.6. Victory Screen

Shows "VICTORY" 2 s after the boss dies and pauses the game, with Return to Main Menu and Quit.

## 4.4. Game Options

There are no adjustable options for graphics, audio, controls or difficulty. The Controls panel only shows the bindings (see 4.3.2.2).

## 4.5. Replaying and Saving

Nothing is saved to disk. The respawn point and progress last until the player returns to the main menu or closes the game, and New Game always starts Area01 from the beginning.

## 4.6. Accessibility

### 4.6.1. Physical

The game can be played with keyboard and mouse or with a gamepad, and the menus work with both. Bindings cannot be changed. Sprint and block are held; lock-on is a toggle. Attack and dodge presses are buffered for 0.5 s, so they do not need exact timing.

### 4.6.2. Hearing

No information is given by sound alone. Attack wind-ups have a glow as well as a sound, hits and blocks have sparks, and health and stamina are shown on the HUD. There is no spoken dialogue. There are no volume settings.

### 4.6.3. Visual

Health, stamina and heals differ in position and shape as well as colour. Attack wind-ups have a sound and an animation as well as the glow. There is no text size, colour-blind or camera shake setting.

# 5. Story, Setting and Character

## 5.1 Story and Narrative

### 5.1.1 Back Story

The slice focuses on combat, and no back story has been written yet.

### 5.1.2 Plot Elements

There are no plot elements in the current build beyond reaching and defeating The Hollow Warden.

### 5.1.3 Game Progression

The story does not change as the player progresses. Progress through the level is described in 4.1.2 and 6.1.7.

### 5.1.4 Cut Scenes

There are no cut scenes.

## 5.2 Game World

### 5.2.1 General Look and Feel of World

The world is a grey box in semester 1. The intended look is dark fantasy, with two reference directions described in 2.6. This will be decided after I do the playtest, on the 18th of January.

### 5.2.2 The Area

#### 5.2.2.1 General Description

Area01 is a grey-box level of six rooms in a straight line, from the start room to the boss room. The rooms are listed in 6.1.4.

#### 5.2.2.2 Physical Characteristics

Flat floors with 4 m high walls and 4 m wide openings between rooms. The hall has four pillars. There are no ceilings, stairs or height changes.

#### 5.2.2.3 Levels that Use Area

Level 1 (see 6.1).

#### 5.2.2.4 Connections to Other Areas

The antechamber connects to the boss room through the boss door. There are no other areas.

### 5.2.3 Boss Room

The boss room is a 24 x 24 m arena with no pillars or other obstacles. The Hollow Warden waits 14 m inside the door.

The player opens the door from the antechamber with Interact. The fight starts when the player steps into the arena: the door shuts and locks, the boss health bar appears and the boss engages. The shut door also blocks the NavMesh, so the boss cannot leave. The door cannot be opened again until the fight ends.

If the player dies, the boss resets and the door reopens. When the boss dies, the door opens and the victory screen follows.

<img src="./media/boss-fight.png" style="width:6in" />

> Figure 5 - The Hollow Warden in the boss room.

## 5.3 Characters

### 5.3.1 Player Character

#### 5.3.1.1 Back Story

Not written yet (see 5.1.1).

#### 5.3.1.2 Look

A hooded knight in steel armour with a blue hood and cloth, carrying a sword and a round shield (see Figure 9).

#### 5.3.1.2.1 Physical Characteristics

The Wanderer: a Blender model of about 45,000 triangles with a sword and shield, skinned to the Mixamo skeleton.

#### 5.3.1.2.2 Animations

All clips come from the Mixamo Sword and Shield Pack.


| **Action**   | **Clip**                                                   | **Animation events**             |
| ------------ | ---------------------------------------------------------- | -------------------------------- |
| Movement     | Idle, walk and run clips, with strafe clips when locked on | OnFootstep                       |
| Attack       | Attack\_Slash                                              | AttackHit, AttackRecover         |
| Dodge        | Sprint\_to\_roll                                           | IFrameStart, IFrameEnd, DodgeEnd |
| Block        | Block, Block\_Idle, Block\_Hit                             | -                                |
| Heal         | PowerUp (placeholder)                                      | HealApply, HealEnd               |
| Hit reaction | Hit\_Body                                                  | HitReactEnd                      |
| Guard break  | Hit\_Shield                                                | -                                |
| Death        | Death\_Backward                                            | -                                |


#### 5.3.1.3 Special Abilities

Dodge roll with an invincibility window, block, heal and lock-on (see 4.2.5.3 and 7.1.4).

#### 5.3.1.4 Statistics


| **Stat**                                        | **Value**                          |
| ----------------------------------------------- | ---------------------------------- |
| Vitality, Endurance, Strength, Precision, Poise | 10 each                            |
| Health                                          | 100                                |
| Stamina                                         | 100, regenerating at 30 per second |
| Defence                                         | 5                                  |
| Max poise                                       | 8                                  |
| Crit chance                                     | 10%                                |
| Heal charges                                    | 3, restoring 40 health each        |
| Walk / run / sprint                             | 1.35 / 3.5 / 5.0 m/s               |


### 5.3.2 Enemy A

#### 5.3.2.1 Look

The Hollow Soldier: a Blender model of about 44,000 triangles with a sword, skinned to the Mixamo skeleton. The body and sword glow orange during attack wind-ups.

#### 5.3.2.2 Attacks

Enemy A has two attacks, a slash and a heavy slash, chosen by weighted random selection (see 8.1.3). Each attack glows orange during its wind-up, and the heavy slash moves forward with its clip's motion. Each swing's speed varies between 0.9x and 1.1x, with the wind-up and hit timing scaled to match.


| **Attack** | **Clip**              | **Range / arc** | **Multiplier** | **Damage** | **Poise damage** | **Block cost** | **Speed range** | **Hyper armour** | **Weight** | **Cooldown** |
| ---------- | --------------------- | --------------- | -------------- | ---------- | ---------------- | -------------- | --------------- | ---------------- | ---------- | ------------ |
| Slash      | Attack\_BackhandSlash | 2.2 m / +/-50°  | x1.0           | 19         | 10               | 20             | 0.9-1.1         | No               | 3          | 1.5 s        |
| Heavy      | Attack\_HeavySlash    | 2.6 m / +/-60°  | x1.5           | 28         | 15               | 30             | 0.9-1.1         | No               | 1          | 4 s          |


Damage is the average against the player's default stats, before the 0.9-1.1 variance and crits. Block cost is the stamina a blocked hit takes.

#### 5.3.2.3 Statistics

Each Enemy A rolls its own walk speed (1.15-1.55 m/s) and run speed (3.0-3.4 m/s) when it spawns, slightly slower than the player's run so the player can disengage. It staggers on the third player slash and recovers for 0.8 s after each attack. Movement, perception and attack-choice values live in its config asset, EnemyA\_Config; attack values are in the AttackData assets and stats are on the prefab.


| **Stat**                 | **Value**                       |
| ------------------------ | ------------------------------- |
| Health                   | 95                              |
| Defence                  | 5                               |
| Max poise                | 25 (staggers on player slash 3) |
| Poise reset delay        | 3 s                             |
| Walk speed               | 1.15-1.55 m/s                   |
| Run speed                | 3-3.4 m/s                       |
| Recovery after an attack | 0.8 s                           |
| Stagger length           | 1.5 s                           |


### 5.3.3 Enemy B

#### 5.3.3.1 Look

The Bulwark: a Blender model of about 49,000 triangles with its own weapon, skinned to the Mixamo skeleton. It is a prefab variant of Enemy A, 1.25 times larger, with the same wind-up glow.

#### 5.3.3.2 Attacks

Enemy B has two attacks, a heavy and a wide sweep. A poise break does not interrupt the heavy (hyper armour), but does interrupt the sweep.


| **Attack** | **Clip**             | **Range / arc** | **Multiplier** | **Damage** | **Poise damage** | **Block cost** | **Speed range** | **Hyper armour** | **Weight** | **Cooldown** |
| ---------- | -------------------- | --------------- | -------------- | ---------- | ---------------- | -------------- | --------------- | ---------------- | ---------- | ------------ |
| Heavy      | Attack\_JumpSlash    | 2.4 m / +/-45°  | x2.0           | 37         | 30               | 50             | 0.9-1           | Yes              | 1          | 7 s          |
| Sweep      | Attack\_BackhandSpin | 2.6 m / +/-120° | x1.2           | 22         | 20               | 30             | 0.85-0.95       | No               | 2          | 3 s          |


Damage and block cost are worked out as in 5.3.2.2.

**Retaliation.** If Enemy B takes 3 hits within 1.8 s outside its own attacks, it sweeps straight away, ignoring its cooldown and reach check. A stagger clears the count.

#### 5.3.3.3 Statistics


| **Stat**                 | **Value**                       |
| ------------------------ | ------------------------------- |
| Health                   | 200                             |
| Defence                  | 15                              |
| Max poise                | 55 (staggers on player slash 6) |
| Poise reset delay        | 8 s                             |
| Walk speed               | 1-1.15 m/s                      |
| Run speed                | 2.3-2.6 m/s                     |
| Recovery after an attack | 1.2 s                           |
| Stagger length           | 2 s                             |


The walk and run speeds are rolled for each enemy when it spawns, as for Enemy A.

### 5.3.4 Boss

#### 5.3.4.1 Look

The boss is called The Hollow Warden. It is a Blender model of about 51,000 triangles with a greatsword, skinned to the Mixamo skeleton. It is a prefab variant of Enemy B at 1.6 times scale, with the same wind-up glow.

#### 5.3.4.2 Phase 1 Attacks


| **Attack** | **Clip**          | **Range / arc** | **Multiplier** | **Damage** | **Poise damage** | **Block cost** | **Speed range** | **Hyper armour** | **Weight** | **Cooldown** |
| ---------- | ----------------- | --------------- | -------------- | ---------- | ---------------- | -------------- | --------------- | ---------------- | ---------- | ------------ |
| Slash      | Attack\_Slash     | 3.6 m / +/-60°  | x1.5           | 28         | 25               | 30             | 0.95-1.05       | No               | 3          | 2 s          |
| Heavy      | Attack\_JumpSlash | 3.6 m / +/-45°  | x2.6           | 48         | 40               | 50             | 0.9-1           | Yes              | 1          | 6 s          |
| Sweep      | Attack\_HeavySpin | 3.8 m / +/-120° | x1.7           | 32         | 30               | 40             | 0.95-1.05       | No               | 2          | 4 s          |


Damage and block cost are worked out as in 5.3.2.2. The boss retaliates with its sweep after 3 hits within 1.8 s, in the same way as Enemy B.

#### 5.3.4.3 Phase 2 Attacks

Phase 2 keeps the three phase 1 attacks with shorter cooldowns (slash 1.5 s, heavy 5 s, sweep 3.5 s) and adds a leap.


| **Attack** | **Clip**            | **Range / arc** | **Multiplier** | **Damage** | **Poise damage** | **Block cost** | **Speed range** | **Hyper armour** | **Weight** | **Cooldown** |
| ---------- | ------------------- | --------------- | -------------- | ---------- | ---------------- | -------------- | --------------- | ---------------- | ---------- | ------------ |
| Leap       | Attack\_JumpSlam360 | 5.5 m / +/-50°  | x2.4           | 45         | 45               | 50             | 0.95-1.05       | Yes              | 2          | 6 s          |


The leap carries the boss up to 3.5 m further through a code lunge, which stops 2.2 m from the player.

#### 5.3.4.4 Statistics


| **Stat**                 | **Value**                        |
| ------------------------ | -------------------------------- |
| Health                   | 600                              |
| Defence                  | 30                               |
| Max poise                | 96 (staggers on player slash 10) |
| Poise reset delay        | 8 s                              |
| Walk speed               | 1.1-1.25 m/s                     |
| Run speed                | 2.8-3.1 m/s                      |
| Recovery after an attack | 1.2 s                            |
| Stagger length           | 1.5 s                            |
| Phase 2 starts at        | 50% health                       |
| Phase 2 attack speed     | x1.15                            |
| Phase 2 recovery time    | x0.7                             |
| Phase 2 movement speed   | x1.2                             |


# 6. Levels

## 6.1 Level 1 - The Area

### 6.1.1 Synopsis

Level 1 is Area01, the only level. The player moves through six rooms in a straight line, fights five regular enemies and finishes with the boss.

### 6.1.2 Introductory Material

There is no introductory cut scene and there are no tutorial prompts. New Game starts the player in the start room, and the controls are listed in the Controls panel.

### 6.1.3 Objectives

Reach the boss room and defeat The Hollow Warden.

### 6.1.4 Map


| **Room**           | **Width x length** | **Contents**                |
| ------------------ | ------------------ | --------------------------- |
| 1. Start room      | 14 x 14 m          | Player start, one Enemy A   |
| 2. Checkpoint room | 8 x 6 m            | Checkpoint 1                |
| 3. Corridor        | 4 x 22 m           | One Enemy B                 |
| 4. Hall            | 22 x 22 m          | Three Enemy A, four pillars |
| 5. Antechamber     | 8 x 8 m            | Checkpoint 2, boss door     |
| 6. Boss room       | 24 x 24 m          | The Hollow Warden           |


<img src="./media/level-map.png" style="width:6in" />

> Figure 6 - Area01 from above, start on the left.

### 6.1.5 Critical Path

Start room into checkpoint room into corridor into hall into antechamber into boss room. There are no side paths or shortcuts.

### 6.1.6 Encounters


| **Room**   | **Enemies**                    |
| ---------- | ------------------------------ |
| Start room | 1 x Enemy A                    |
| Corridor   | 1 x Enemy B                    |
| Hall       | 3 x Enemy A                    |
| Boss room  | The Hollow Warden (two phases) |


Beaten enemies stay dead when the player rests and come back when the player dies or restarts from the checkpoint.

### 6.1.7 Level Walkthrough

1. **Start room.** The player starts at the far end, facing one Enemy A.
2. **Checkpoint room.** Resting at checkpoint 1 sets the respawn point.
3. **Corridor.** Enemy B stands in the 4 m wide corridor, so it cannot be passed without entering its reach.
4. **Hall.** Three Enemy A are spread through the room, with four pillars.
5. **Antechamber.** Resting at checkpoint 2 moves the respawn point next to the boss door.
6. **Boss room.** The door shuts behind the player and the fight starts. At 50% health the boss enters phase 2. The victory screen appears 2 s after it dies.

### 6.1.8 Closing Material

The victory screen, which returns to the main menu. There are no credits.

## 6.2 Training Level

There is no separate training level. The Playground scene is a development test scene and is not in the build.

# 7. Interface

## 7.1 Visual System

### 7.1.1 HUD

The HUD sits in the top-left: a red health bar, a green stamina bar below it, and pips for the remaining heal charges. Poise is hidden from the player. During the boss fight, the boss's name and health bar are shown at the bottom of the screen.

### 7.1.2 Menus

All menus work with mouse, keyboard and gamepad, and use the MedievalSharp font.


| **Menu**       | **Options**                                                             |
| -------------- | ----------------------------------------------------------------------- |
| Main menu      | New Game, Controls, Quit                                                |
| Pause menu     | Resume, Restart from Checkpoint, Controls, Quit to Main Menu, Quit Game |
| Controls panel | Back                                                                    |
| Victory screen | Return to Main Menu, Quit                                               |


### 7.1.3 Rendering System

Universal Render Pipeline (URP) 17.6.0.

### 7.1.4 Camera

The camera is built with Cinemachine 6.6.0 and uses two cameras: a free-look orbit camera driven by the Look input, and a lock-on camera that frames both the player and the target. Locking on raises the lock-on camera's priority and Cinemachine blends between them.


| **Lock-on rule** | **Behaviour**                                                                                                                                             |
| ---------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Acquire          | Targets within 20 m, inside 60° of the camera's forward direction and in line of sight. The one closest to the centre of the screen is chosen.            |
| Release          | Pressing lock-on again, the target dying, or the target moving beyond 25 m. The gap between 20 m and 25 m stops the lock flickering at the edge of range. |
| Switch           | A stick flick or a fast mouse swipe, with a 0.5 s cooldown. The nearest target on screen in that direction is chosen.                                     |


### 7.1.4.1 Positioning


| **Camera** | **Position**                                                                                              | **Field of view** |
| ---------- | --------------------------------------------------------------------------------------------------------- | ----------------- |
| Free look  | Orbits the player at a radius of 4 m, with vertical movement limited to between -10° and 60°              | 40°               |
| Lock-on    | Follows 4 m behind the player, 0.6 m to the side and 0.6 m up, and aims at the group of player and target | 40°               |


### 7.1.4.2 Collision Handling

Both cameras use Cinemachine's Deoccluder, which pulls the camera forward when level geometry blocks its view of the player. The camera keeps a 0.2 m radius from walls. 

### 7.1.5 Lighting Models

One real-time directional light with soft shadows, plus ambient light from the default skybox. No lighting is baked. Tonemapping, bloom and vignette are applied through a global volume. The wind-up glow and the shield flash are emissive materials.

## 7.2 Control System

Controls use the Input System with one Input Actions asset. A single PlayerInputHandler reads input and passes it to the rest of the game, so no gameplay script reads devices directly. Keyboard and mouse and gamepad are both supported.


| **Action**   | **Keyboard and mouse** | **Gamepad**       |
| ------------ | ---------------------- | ----------------- |
| Move         | WASD                   | Left stick        |
| Look         | Mouse                  | Right stick       |
| Sprint       | Left Shift             | Left stick press  |
| Lock-on      | Middle mouse button    | Right stick press |
| Attack       | Left mouse button      | West button       |
| Dodge        | Space                  | East button       |
| Block (hold) | Right mouse button     | Left shoulder     |
| Heal         | R                      | North button      |
| Interact     | E                      | South button      |
| Pause        | Esc                    | Start             |


## 7.3 Audio

The game has footsteps, combat sounds and wind-up sounds (see 7.5). There is no ambient sound or voice acting yet.

## 7.4 Music

There is no music in the current build.

## 7.5 Sound Effects

**Footsteps.** OnFootstep animation events sit on every foot contact in the locomotion and strafe clips. Events from clips with less than half the blend weight are ignored, so blend trees do not play double footsteps. Each step plays a random clip with slight pitch and volume variation and never repeats the same clip twice in a row.

**Impact feedback.** Every landed or blocked hit plays a sound, throws sparks, shakes the camera and freezes the game briefly. Shake is multiplied by the attack's damage multiplier.


| **Event**     | **Hit-stop (s)** | **Shake** | **Sparks** | **Sound**                  |
| ------------- | ---------------- | --------- | ---------- | -------------------------- |
| Player hits   | 0.06             | 0.12      | 14         | Body hit (3 variations)    |
| Player kills  | 0.14             | 0.25      | 30         | Heavy body hit             |
| Player is hit | 0.07             | 0.22      | 12         | Body hit (3 variations)    |
| Block         | 0.05             | 0.12      | 18         | Sword clash (3 variations) |
| Guard break   | 0.12             | 0.30      | 32         | Hammer on metal            |


Each swing also has a whoosh on its AttackHit event, and enemies play a sword-drawing sound as a wind-up starts. Both are pitched lower for Enemy B and the boss.

**Sources.** The sounds are free recordings, not made for this project: metal clashes for blocks, a hammer on metal for the guard break, body impacts for hits and kills, short swishes for swings. Pitch varies by about 6% on every hit and swing so repeats sound less identical.

## 7.6 Help System

The Controls panel in the main and pause menus lists every binding. An on-screen prompt shows the key and action when the player is close to a checkpoint or the boss door. There are no tutorial messages yet.

# 8. Artificial Intelligence

## 8.1 Enemy AI

### 8.1.1 Architecture

Enemy AI uses a small generic hierarchical finite state machine: states can contain their own sub-state machines, so behaviour like "Combat" is broken into smaller states without one large switch statement. All behaviour values (ranges, speeds, attack list, weights, cooldowns, recovery time) live in a config asset, so Enemy B is mostly a new config, an animator override and a prefab variant, and the boss is built the same way. Enemies reuse the player's combat systems: CombatStats, HitResolver, AttackData, poise and the lock-on target.

**Why not behaviour trees.** I considered behaviour trees, but the enemies do not have very complex AI with a lot of different behaviours, so an HFSM is less work. HFSMs are commonly used in the games industry, and the strict hierarchy of a behaviour tree can make it less reactive [(Dragert, Kienzle and Verbrugge, 2012)](#122-academic-references).

### 8.1.2 States and Transitions


| **State**          | **Behaviour**                                                                         | **Leaves when**                                                                |
| ------------------ | ------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------ |
| Idle / Patrol      | Waits at its spawn point, or patrols if it has patrol points (none are set in Area01) | Notices the player                                                             |
| Alert              | Turns towards the player                                                              | Moves to Chase                                                                 |
| Chase              | Follows a NavMesh path at its rolled run speed                                        | In attack range (Combat); player beyond 18 m or enemy 20 m from spawn (Return) |
| Combat: Reposition | Holds 1.3-1.8 m from the player (Enemy A), strafing or backing off                    | An attack is chosen                                                            |
| Combat: Attack     | Wind-up with orange glow, then the swing                                              | The attack ends                                                                |
| Combat: Recover    | Recovery window (0.8 s for Enemy A), open to punishment                               | Back to Reposition                                                             |
| Staggered          | Poise broken; the current attack is cancelled unless it has hyper armour              | Stagger ends                                                                   |
| Return             | Walks back to its spawn point; fights back if hit                                     | Arrives home, or notices the player again 5 m back inside the leash            |
| Dead               | Body falls; lock-on target disabled                                                   | -                                                                              |


<img src="./media/enemy-states.png" style="width:6in" />

> Figure 7 - The enemy state machine. Combat has its own sub-state machine.

### 8.1.3 Attack Selection

In Reposition, the enemy picks an attack by weighted random choice from the attacks that are off cooldown and in reach, as long as it has any stamina left. Each attack's weight and cooldown are set in the config, so different enemy types can favour different attacks without code changes.

### 8.1.4 Group Coordination

Enemies take turns. An enemy that is ready to attack waits while another enemy is swinging, and for 0.5 s after that swing ends (groupAttackGap in the config). While it waits it keeps its distance and strafes. Retaliation attacks ignore the turn. In a test with three Enemy A, an attack started about every 1.8 s and two were never swinging at once.

## 8.2 Boss AI

The boss uses the same state machine as the regular enemies, with a BossConfig asset that adds the phase 2 values.


| **Behaviour**        | **Regular enemies**                    | **Boss**                                        |
| -------------------- | -------------------------------------- | ----------------------------------------------- |
| Starting a fight     | Notices the player by sight or hearing | Waits until the player enters the arena         |
| Giving up            | Returns to its spawn point             | Never gives up during the fight                 |
| When the player dies | Walks home, then resets on respawn     | Stands still, then resets to phase 1 on respawn |
| Phases               | One                                    | Two                                             |


**Phase transition.** The hit that takes the boss to 50% health or below cancels what it is doing and starts the PhaseTransition state, a sword flourish (the Idle\_SwordSwing clip). The boss cannot be staggered during it but still takes damage. When it ends, phase 2 begins: the leap is added, and attacks, recovery and movement are faster (see 5.3.4.4).

## 8.3 Support AI

### 8.3.1 Player and Collision Detection

Enemies notice the player by sight or by hearing. Sight covers 10 m in a 60° cone either side of the enemy's forward direction and needs line of sight. Hearing depends on how the player moves: walking can be heard within 2 m, running within 7 m and sprinting within 12 m, so the player can sneak up behind an enemy by walking. Once chasing, an enemy gives up if the player is more than 18 m away or it is more than 20 m from its spawn point.

### 8.3.2 Pathfinding

Pathfinding uses Unity's AI Navigation package with a baked NavMesh. The NavMeshAgent only plans the path; code moves the enemy along it at the speeds it rolled on spawn and keeps it on the mesh, using the same no-sliding blend setup as the player.

# 9. Technical

## 9.1 Target Hardware

A 64-bit Windows 10 or 11 PC with a dedicated graphics card, aiming for 60 fps (see 11.6.3). The current build is about 187 MB. Minimum specifications have not been measured yet.

## 9.2 Development Hardware and Software


| **Item**         | **Specification**                  |
| ---------------- | ---------------------------------- |
| Processor        | Intel Core i7-13650HX              |
| Graphics         | NVIDIA GeForce RTX 5070 Laptop GPU |
| Memory           | 16 GB                              |
| Storage          | 1 TB SSD                           |
| Operating system | Windows 11 Home                    |
| Software         | See 1.3                            |


## 9.3 Development Procedures and Standards

Work is done on feature branches on GitHub, and I make all commits myself after reviewing the changes. AI-assisted work is done with Claude Code, constrained by a local CLAUDE.md file (kept out of the repository) that records the tech stack, the design rules (no colliders, event-driven combat, deterministic hits) and boundaries (no package installs or changes outside the project folder without asking). Each task starts with a plan that I create and review before any code is written and ends with automated Play-mode tests, and also my own playtests (see 11.6.1).

## 9.4 Game Engine

Unity 6.6 is used for this project; it is a supported version and will continue to be supported for a while as there is no end-of-support date announced.

## 9.5 Scripting Language

C#. The main scripts and how they connect are shown below. The player and the enemies share HitResolver and CombatStats, so both fight by the same rules.

<img src="./media/system-overview.png" style="width:6in" />

> Figure 8 - The main systems and the information passed between them.

## 9.6 AI-Assisted Development


| **Date**   | **Tool**                | **Task**                                                                                                                                 | **How the output was checked**                                                                                                                    |
| ---------- | ----------------------- | ---------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------- |
| 10/2026    | Claude (Anthropic)      | Template for the FYP plan                                                                                                                | Reviewed and filled in by me.                                                                                                                     |
| 10/2026    | Claude (Anthropic)      | Initial damage formula                                                                                                                   | Explained and then adjusted by me.                                                                                                                |
| 10/2026    | Claude (Anthropic)      | Colour palette extraction from reference art                                                                                             | Checked against the reference images.                                                                                                             |
| 15/10/2026 | Claude (Anthropic)      | GDD structure combined from two templates                                                                                                | Checked against both templates removed unnecessary parts.                                                                                         |
| 10/2026    | Claude Code (Anthropic) | Player controller, camera and lock-on scripts                                                                                            | Plan reviewed before coding; tested in Play mode; scripts explained to the supervisor.                                                            |
| 29/10/2026 | Claude Code (Anthropic) | Footstep audio, combat state machine with event queue, hit resolution with i-frames                                                      | Plan reviewed; scripted Play-mode timing tests; animation events placed by me.                                                                    |
| 11/2026    | Claude Code (Anthropic) | Stats, damage formula, stamina, poise, Enemy A hierarchical FSM, automated tests                                                         | Plans reviewed; damage numbers checked by hand; tests run from the editor menu.                                                                   |
| 12/11/2026 | Claude Code (Anthropic) | Code-driven movement, block, heal, enemy hearing                                                                                         | Plan reviewed; 80 automated checks; play-tested by me, modified and fixed by me.                                                                  |
| 20/11/2026 | Claude Code (Anthropic) | Enemy B, Area01 grey box, checkpoints, death and respawn                                                                                 | Automated Play-mode tests. Verified myself by playtesting.                                                                                        |
| 03/12/2026 | Claude Code (Anthropic) | Main menu, pause menu, balance changes                                                                                                   | Automated Play-mode tests.<br>Verified myself by playtesting, and also manually tuning the values myself.                                         |
| 22/12/2026 | Claude Code (Anthropic) | Boss fight and victory screen                                                                                                            | Automated Play-mode tests. Verified myself by playtesting.                                                                                        |
| 28/12/2026 | Claude Code (Anthropic) | Character and weapon models, generated by scripts in Blender; animation changes; hit-stop, camera shake and sparks; balance spreadsheet; | 182 automated checks; the attack speed and turn-taking came from my own playtest. Read over the balance sheet and checked over the values myself. |
| 29/12/2026 | Claude Code (Anthropic) | GDD: figures and references filled in from the project                                                                                   | I double-checked the figures myself in the project and compared them to the GDD and balance sheet.                                                |
| 30/12/2026 | Claude Code (Anthropic) | GDD: proofreading, short descriptions of the build, title page image.                                                                    | Reviewed the title image before using it. Checked the suggested corrections.                                                                      |


# 10. Game Art

## 10.1 Concept Art

No concept art was drawn for this project. The two reference directions and their palettes are in 2.6.

## 10.2 Style Guides

There is no separate style guide. The rules followed so far are:

- Every character uses the Mixamo skeleton, one material and 2048 x 2048 textures.
- The orange glow is only used for attack wind-ups, so it always means an attack is coming.
- Menus and the HUD use the MedievalSharp font.
- The world palette will come from the direction chosen in 2.6.

## 10.3 Characters

The four characters were made in Blender and share the Mixamo skeleton, so they can use the same animation clips. Each has one material with 2048 x 2048 albedo, normal and mask (metallic, occlusion, smoothness) textures.

<img src="./media/characters.png" style="width:6in" />

> Figure 9 - The Wanderer, Hollow Soldier, Bulwark and Hollow Warden, front and back. Not to scale: in the game the Bulwark is 1.25 times and the Warden 1.6 times larger.


| **Character**     | **Role** | **Triangles (body)** |
| ----------------- | -------- | -------------------- |
| The Wanderer      | Player   | 45,150               |
| Hollow Soldier    | Enemy A  | 44,483               |
| Bulwark           | Enemy B  | 48,930               |
| The Hollow Warden | Boss     | 51,090               |


## 10.4 Environments

Area01 is grey box: ProBuilder geometry with grid materials, and plain colours for the checkpoints, boss door and boss spawn. The environment art has not been made.

## 10.5 Equipment


| **Item**     | **Used by**       | **Triangles** |
| ------------ | ----------------- | ------------- |
| Sword        | The Wanderer      | 3,456         |
| Round shield | The Wanderer      | 4,200         |
| Sword        | Hollow Soldier    | 3,700         |
| Cleaver      | Bulwark           | 4,200         |
| Greatsword   | The Hollow Warden | 2,520         |


Equipment is part of the character's look and cannot be changed in the game.

## 10.6 Miscellaneous

Hit sparks are a particle effect. Menus and the HUD use the MedievalSharp font (see 12.1.5).

# 11. Project Management

## 11.1 Project Methodology

The project uses a solo adaptation of Scrum. I chose this approach because the design depends on playtest feedback and the supervisor meets me every Friday, which gives a natural sprint review.

## 11.2 Detailed Schedule

The FYP is worth 15 credits, which corresponds to 375-450 hours for the whole year, including all contingency.


| **Period** | **Weeks**         | **Hours per week** | **Total hours**               | Actual |
| ---------- | ----------------- | ------------------ | ----------------------------- | ------ |
| Semester 1 | 8 (sprints 1-4)   | 12.5               | 100                           | 106    |
| Semester 2 | 12 (sprints 5-10) | 25                 | 300                           |        |
| Total      |                   |                    | 400 (320 planned + 80 buffer) |        |




&nbsp;


| **Sprint** | **Weeks** | **Goal**                                                                                                                                   | **Milestone**                           |
| ---------- | --------- | ------------------------------------------------------------------------------------------------------------------------------------------ | --------------------------------------- |
| 1          | 1-2       | Project setup (Unity 6.6, GitHub, Trello); player movement and camera, evaluation plan and Ethics form                                     | Ethics form submitted                   |
| 2          | 3-4       | Stats and damage formula, stamina, poise and stagger, Enemy A with hierarchical FSM, code-driven movement, block and heal, automated tests | Player combat feature-complete; Enemy A |
| 3          | 5-6       | Enemy B, Area01 grey-box level, checkpoints, death and respawn                                                                             | Enemy B; Area01 grey box                |
| 4          | 7-8       | Menus, boss battle, character and weapon models, hit feedback, balance                                                                     | Grey-box demo; Report 1                 |
| 5          | 9-10      | Fixes from the Report 1 feedback; formal playtest round 1 on the demo; choose the art direction                                            | Playtest round 1; art direction chosen  |
| 6          | 11-12     | Environment art and lighting                                                                                                               | Start room to hall dressed              |
| 7          | 13-14     | Boss room art, music and ambient sound, final heal animation                                                                               | Whole level dressed                     |
| 8          | 15-16     | Formal playtest round 2; balance changes                                                                                                   | Playtest round 2                        |
| 9          | 17-18     | Changes from round 2; stat upgrades if time allows                                                                                         | Feature freeze                          |
| 10         | 19-20     | Final fixes, report and demo video                                                                                                         | Final build and report                  |


*The GDD is written alongside development in every sprint.*

## 11.3 Schedule Management

Trello. It is free, its Kanban board matches a solo sprint workflow. Board link: [Mino - The Dark Worlds | Trello](https://trello.com/b/swWzzPfW/mino-the-dark-worlds)

## 11.4 Version Control

Git with GitHub. GitHub provides free hosting and a full commit history as evidence of progress. A Unity .gitignore excludes generated folders, and Git LFS stores large binary assets (models, textures, audio).

## 11.5 Risk Analysis


| **ID** | **Risk**                                    | **Likelihood** | **Impact** | **Mitigation**                                                                                                 |        |
| ------ | ------------------------------------------- | -------------- | ---------- | -------------------------------------------------------------------------------------------------------------- | ------ |
| R1     | Tasks take longer than planned              | High           | Medium     | 20% buffer per sprint; stretch goals cut first                                                                 |        |
| R2     | Scope exceeds the 400-hour budget           | Medium         | High       | Scope reduced to one area, boss room and two enemy types; hours logged per sprint and compared with the budget |        |
| R3     | Animation-driven combat feels wrong         | Medium         | High       | Combat test scene in sprint 2 to tune timings before level work                                                |        |
| R4     | Lack of art and animation assets            | Medium         | Medium     | Mixamo and free assets; grey box until semester 2                                                              |        |
| R5     | Clashes with other modules' deadlines       | High           | Medium     | Small sprint goals; progress reviewed at Friday calls                                                          |        |
| R6     | Ethics approval delayed, blocking playtests | Medium         | High       | Ethics form submitted in sprint 1                                                                              | Closed |


## 11.6 Test Plan

### 11.6.1 Functional Testing

Each feature is checked against its description in this document before its Trello card is closed. The combat test scene shows a debug readout for every hit (range, angle, each term of the damage formula) to verify the formula.

**Automated tests.** Eleven Play-mode tests with 182 checks run from the editor menu (MTDW then Tests then Run All), each in a fresh Play session, and print a pass or fail verdict. All pass.


| **Test**             | **Checks** | **Covers**                                                                    |
| -------------------- | ---------- | ----------------------------------------------------------------------------- |
| PlayerLocomotion     | 18         | Speeds, no sliding, sprint-turn sliding, roll distance, strafe speed, lunge   |
| CombatRegression     | 16         | Input buffering, i-frames, stamina, poise, stagger, unlocked swings, hit-stop |
| BlockHeal            | 21         | Block, guard break, heal and its interruption                                 |
| EnemyPerceptionLeash | 13         | Sight, hearing, leash, chase speed, disengaging                               |
| EnemyCombatDodge     | 8          | Attack loop, telegraph, dodging enemy attacks                                 |
| EnemyStaggerDeath    | 7          | Stagger and death                                                             |
| EnemyB               | 15         | Retaliation, high poise, hyper armour, sweep arc                              |
| GroupFight           | 6          | Three enemies taking turns, player swing timing                               |
| CheckpointRespawn    | 27         | Resting, death screen, respawn, enemy reset                                   |
| Boss                 | 26         | Fight start, locked door, phase change, reset, victory                        |
| MenuFlow             | 25         | Pause, restart, input blocked while paused, victory screen                    |


The tests caught real bugs during development: the slash creeping forward on every swing, sliding when turning while sprinting, the lunge pushing the player into the enemy, and an unreliable dodge test.

### 11.6.2 Playtesting and Evaluation

The product is evaluated through playtesting with questionnaires. The plan below is the basis for the Ethics form, which was submitted in sprint 1. Ethics approval was granted before any of the data was collected. The first questionnaire is available at [Mino The Dark Worlds - Playtest Questionnaire – Fill out form](https://forms.cloud.microsoft/e/x6AL3v09kv)


| **Item**      | **Plan**                                                                                                                                                                                                                                                    |
| ------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Sessions      | Informal grey-box playtest in sprint 4 (feedback notes only). Formal round 1 on the grey-box demo on 18 January 2027, after the interview. Formal round 2 in sprint 8.                                                                                      |
| Participants  | 10 volunteers aged 18+ per formal round, students or other adults. Prior Souls-like experience recorded as a category (none / some / a lot).                                                                                                                |
| Procedure     | Information sheet and consent form, 10-20 minutes of play with a printed control sheet and no other help, questionnaire about 5 to 10 minutes long.                                                                                                         |
| Instrument 1  | Game Experience Questionnaire core module [(IJsselsteijn, de Kort and Poels, 2013)](#122-academic-references), competence, challenge, tension/annoyance and positive affect.                                                                                |
| Instrument 2  | Custom 5-point Likert items mapped to the design pillars, e.g. "Enemy attacks were easy to read before they hit", "When I was hit, I understood why", "Damage variation felt fair", "Hits felt impactful", "When I ran out of stamina it was my own fault". |
| Instrument 3  | Open questions: best moment, most frustrating moment, suggested change.                                                                                                                                                                                     |
| Observation   | Anonymous counts recorded by the game or the observer: deaths, cause of death (e.g. stamina depleted), time to reach the boss.                                                                                                                              |
| Data handling | Anonymous, no names or identifying data stored. Stored on OneDrive and deleted after grading.                                                                                                                                                               |
| Analysis      | Descriptive statistics per item and per pillar; round 1 and round 2 compared; findings added to the backlog and summarised in this document.                                                                                                                |


### 11.6.3 Performance Testing

Unity Profiler checks against the 60-fps target at the end of each semester-2 sprint.

## 11.7 Semester 1 Reflection

- What went well - All the sprints went well, and I did end up with a playable grey-box demo, that can in fact be played from the main menu to the victory screen. I logged 106 hours versus the 100 planned hours, but I accounted for that in the "buffer". Planning a shared, data-driven framework paid off because I was able to reuse all the same combat code and same states for all three enemies, with a new configuration for each.
- What was the hardest - Since my original controller used a root motion, the character's movement was in turn determined by the animation clips. I changed it to be code-driven movement in sprint 2 after receiving feedback from my supervisor. Although I had to redo some work, this allowed me to control speed as a design value. Another issue was the event queue, which resulted in deadlock when processing only from the front since a waiting attack prevented the event that ended the current swing.
- What I would do differently -  I would playtest by hand earlier, instead of leaving group fights until sprint 4. I would also commit smaller changes more often and also write the report as I went, rather than leaving a lot of it near the deadline. AI tools sped up the work, but it can get sidetracked easily and go off script and give you completely different outcomes than expected, so I had to go over the work myself, fix values and check whether it's following my intended design.
- What did I learn - Passing tests do not guarantee that the game feels right. The automated checks were successful; however, some of the combat was too difficult for me to play because the player's attack took too long and the timing was off, so I shortened the attack and made enemies take turns.
- What comes next in semester 2 - Semester 2 starts with the first formal playtest on the 18th of January but before that I have the Q&amp;A on Wednesday the 6th of January. The playtest results will guide the balance changes and the choice of art direction, followed by the environment art, music and a second playtest, and if I have time, I will try to implement some stretch goals.

# 12. Appendices

## 12.1. Credits

### 12.1.1 Images


| **Asset**                  | **Author / Source**                                                             | **Licence** | **Link**                                                                                                                                                                                              |
| -------------------------- | ------------------------------------------------------------------------------- | ----------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Title page image           | Rendered in Blender from the project's own models, with Claude Code (Anthropic) | -           | Docs/media/title-image.png                                                                                                                                                                            |
| Reference art, direction A | Luis Lopers, ArtStation                                                         | -           | [ArtStation - souls like](https://www.artstation.com/artwork/xzO5d4)                                                                                                                                  |
| Reference art, direction B | Oana Runaldi, ArtStation                                                        | -           | [ArtStation - Radiant Resilience: A Glowing Escape from Chaos and Despair 5 \| Artworks](https://www.artstation.com/marketplace/p/YBW7y/radiant-resilience-a-glowing-escape-from-chaos-and-despair-5) |


### 12.1.2 Models


| **Asset**                                                                    | **Author / Source**                                                                | **Licence** | **Link**                                                           |
| ---------------------------------------------------------------------------- | ---------------------------------------------------------------------------------- | ----------- | ------------------------------------------------------------------ |
| Wanderer, Hollow Soldier, Bulwark and Hollow Warden, with weapons and shield | Made for this project in Blender from scripts written with Claude Code (Anthropic) | -           | Source\~ folder of each character in Assets/Project/Art/Characters |


### 12.1.3 Animations


| **Asset**             | **Author / Source** | **Licence** | **Link**                            |
| --------------------- | ------------------- | ----------- | ----------------------------------- |
| Sword and Shield Pack | Mixamo (Adobe)      | Free        | [Mixamo](https://www.mixamo.com/#/) |


### 12.1.4 Audio


| **Asset** (original file name)                                  | **Author / Source**                                      | **Licence** | **Link**                                                                                  |
| --------------------------------------------------------------- | -------------------------------------------------------- | ----------- | ----------------------------------------------------------------------------------------- |
| Swing\_1 to 3 (swing, swing2, swing3), WindUp (sword-unsheathe) | artisticdude, RPG Sound Pack                             | CC0 1.0     | [OpenGameArt](https://opengameart.org/content/rpg-sound-pack)                             |
| Block\_1 to 3 (sword\_clash 2, 4 and 7)                         | StarNinjas, 20 Sword Sound Effects (Attacks and Clashes) | CC0 1.0     | [OpenGameArt](https://opengameart.org/content/20-sword-sound-effects-attacks-and-clashes) |
| Hit\_1 to 3 (hit14, hit17, hit23), Kill (hit21)                 | Independent.nu, 37 hits/punches (submitted by qubodup)   | CC0 1.0     | [OpenGameArt](https://opengameart.org/content/37-hitspunches)                             |
| GuardBreak (metal-hammer-hit-02)                                | Vehicle, Fantasy Sound Effects (Tinysized SFX)           | CC0 1.0     | [OpenGameArt](https://opengameart.org/content/fantasy-sound-effects-tinysized-sfx)        |
| Footsteps (footstep-on-concrete-1 to 4)                         | SFX Library                                              | Free        | [SFX Library](https://www.sfxlibrary.com/category/footstep)                               |


The combat sounds were trimmed, converted to mono and levelled for the game. Full sources are in 12.1.6.

### 12.1.5 Other


| **Asset**          | **Author / Source** | **Licence**               | **Link**                           |
| ------------------ | ------------------- | ------------------------- | ---------------------------------- |
| MedievalSharp font | wmk69               | SIL Open Font License 1.1 | [OFL](https://openfontlicense.org) |


### 12.1.6 Asset Sources

artisticdude (2011). *RPG Sound Pack*. \[online\] OpenGameArt.org. Available at: [https://opengameart.org/content/rpg-sound-pack](https://opengameart.org/content/rpg-sound-pack) \[Accessed 28 Dec. 2026\].

Independent.nu (2009). *37 hits/punches*. \[online\] OpenGameArt.org. Available at: [https://opengameart.org/content/37-hitspunches](https://opengameart.org/content/37-hitspunches) \[Accessed 28 Dec. 2026\].

SFX Library (n.d.). *Footstep sound effects*. \[online\] Available at: [https://www.sfxlibrary.com/category/footstep](https://www.sfxlibrary.com/category/footstep) \[Accessed 29 Oct. 2026\].

StarNinjas (2021). *20 Sword Sound Effects (Attacks and Clashes)*. \[online\] OpenGameArt.org. Available at: [https://opengameart.org/content/20-sword-sound-effects-attacks-and-clashes](https://opengameart.org/content/20-sword-sound-effects-attacks-and-clashes) \[Accessed 28 Dec. 2026\].

Vehicle (2015). *Fantasy Sound Effects (Tinysized SFX)*. \[online\] OpenGameArt.org. Available at: [https://opengameart.org/content/fantasy-sound-effects-tinysized-sfx](https://opengameart.org/content/fantasy-sound-effects-tinysized-sfx) \[Accessed 28 Dec. 2026\].

## 12.2. Academic References

Dragert, C., Kienzle, J. and Verbrugge, C. (2012). *Statechart-based AI in practice*. In: *Proceedings of the AAAI Conference on Artificial Intelligence and Interactive Digital Entertainment*, 8(1), pp.136-141. \[online\] Available at: [https://doi.org/10.1609/aiide.v8i1.12515](https://doi.org/10.1609/aiide.v8i1.12515) \[Accessed 30 Dec. 2026\].

Hunicke, R., LeBlanc, M. and Zubek, R. (2004). *MDA: A formal approach to game design and game research*. In: *Proceedings of the AAAI Workshop on Challenges in Game AI*. \[online\] AAAI, pp.1-5. Available at: [https://users.cs.northwestern.edu/\~hunicke/MDA.pdf](https://users.cs.northwestern.edu/~hunicke/MDA.pdf) \[Accessed 15 Oct. 2026\].

IJsselsteijn, W.A., de Kort, Y.A.W. and Poels, K. (2013). *The game experience questionnaire*. \[online\] Eindhoven: Technische Universiteit Eindhoven. Available at: [https://research.tue.nl/en/publications/the-game-experience-questionnaire/](https://research.tue.nl/en/publications/the-game-experience-questionnaire/) \[Accessed 15 Oct. 2026\].

Pichlmair, M. and Johansen, M. (2022). *Designing game feel: A survey*. IEEE Transactions on Games, 14(2), pp.138-152. \[online\] Available at: [https://doi.org/10.1109/TG.2021.3072241](https://doi.org/10.1109/TG.2021.3072241) \[Accessed 30 Dec. 2026\].

Sweetser, P. and Wyeth, P. (2005). *GameFlow: A model for evaluating player enjoyment in games*. Computers in Entertainment, 3(3), p.3. \[online\] Available at: [https://doi.org/10.1145/1077246.1077253](https://doi.org/10.1145/1077246.1077253) \[Accessed 30 Dec. 2026\].

## 12.3. Project Logs


| **Sprint** | **Planned**                                                             | **Completed**                                                                                                                                                                                                             | **Hours** | **Notes**                                                              |
| ---------- | ----------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------- | ---------------------------------------------------------------------- |
| 1          | Project setup; player movement and camera; evaluation plan; Ethics form | Setup; controller; camera with lock-on; Ethics form submitted. Ahead of plan: footsteps, combat state machine with event queue, dodge with i-frames.                                                                      | 26        | Movement later changed from root motion to code (supervisor feedback). |
| 2          | Combat systems and first enemy                                          | Stats, damage formula, stamina, HUD, poise, Enemy A, code-driven movement, block, heal, 80 automated checks.                                                                                                              | 32        | Next: Enemy B, grey-box level and checkpoint.                          |
| 3          | Enemy B, grey-box level and checkpoint                                  | Enemy B with retaliation and hyper armour, Area01 grey box, checkpoints, death screen and respawn (20/11/2026).                                                                                                           | 26        |                                                                        |
| 4          | Menus (UI), boss battle, weapon models, hit feedback, balance           | Main menu, pause and controls screens, boss with two phases and victory screen, character and weapon models, impact effects, combat sounds, balance spreadsheet, group combat changes, 182 automated checks (28/12/2026). | 22        |                                                                        |


