# Mino The Dark Worlds (MTDW)

A Souls-like third-person action RPG vertical slice for Windows PC, built in Unity as a final year project for the BSc (Hons) Applied Computing in Game Development. It has one grey-box area with two enemy types, checkpoints and a two-phase boss.

The full design is in the [Game Design Document](Docs/GDD.md).

## Requirements

- Unity 6.6 (6000.6.0f1)
- [Git LFS](https://git-lfs.com), which stores the models, animations, textures and audio

## Getting started

```
git lfs install
git clone https://github.com/AiridasBalkus/Final-Year-Project-MTDW.git
```

Open the folder in Unity Hub with the version above, open `Assets/Scenes/MainMenu.unity` and press Play. If models or audio are missing after cloning, run `git lfs pull`.

| Scene | Purpose | In build |
|---|---|---|
| `MainMenu` | Start here: New Game, Controls, Quit | Yes |
| `Area01` | The level and boss fight | Yes |
| `Playground` | Test scene for combat and enemy AI | No |

## Controls

| Action | Keyboard and mouse | Gamepad |
|---|---|---|
| Move | WASD | Left stick |
| Look | Mouse | Right stick |
| Sprint | Left Shift | Left stick press |
| Lock-on | Middle mouse button | Right stick press |
| Attack | Left mouse button | West button |
| Dodge | Space | East button |
| Block (hold) | Right mouse button | Left shoulder |
| Heal | R | North button |
| Interact | E | South button |
| Pause | Esc | Start |

## Tests

Scripted Play-mode tests run from **MTDW → Tests → Run All** in the Unity menu bar. Results are printed to the Console. See the [tests README](Assets/Project/Tests/README.md) for what each test covers.

## Project layout

| Folder | Contents |
|---|---|
| `Assets/Project/Scripts/` | Game code, one folder per feature |
| `Assets/Project/Data/` | Attack, enemy, weapon and movement values |
| `Assets/Project/Prefabs/` | Player, enemies, weapons and UI |
| `Assets/Project/Art/`, `Animation/`, `Audio/` | Models, clips, animators, fonts and sounds |
| `Assets/Project/Tests/` | Play-mode tests |
| `Assets/Scenes/` | The three scenes |
| `Docs/` | Game Design Document, its images and the balance spreadsheet ([MTDW-Balance.xlsx](Docs/MTDW-Balance.xlsx)) |

## Credits

- Character and weapon models: made for this project in Blender from scripts written with Claude Code (Anthropic), with the `.blend` files in the `Source~` folder of each character in `Assets/Project/Art/Characters/`
- Combat sounds (`Assets/Project/Audio/Combat/`): CC0 sounds from OpenGameArt by artisticdude, StarNinjas, Independent.nu and Vehicle
- Footsteps (`Assets/Project/Audio/Player/`): [SFX Library](https://www.sfxlibrary.com/category/footstep). Links for all sounds are in `Docs/GDD.md`, 12.1.4
- Animations and character skeleton: [Mixamo](https://www.mixamo.com/) (Adobe), Sword and Shield Pack
- Font: MedievalSharp by wmk69, [SIL Open Font License 1.1](Assets/Project/Art/Fonts/MedievalSharp/OFL.txt)

Reference images and sources are credited in the [Game Design Document](Docs/GDD.md#121-credits).
