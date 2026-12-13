# ArcaneTowers

2D lane-defense and card-battle game built in **Unity 6 (`6000.6.7f1`)**. Players deploy fantasy troops and cast tactical spells across a two-lane arena separated by a river and two bridges to destroy the enemy's defensive towers and main core before the match timer runs out.

## Overview & Gameplay Loop

* **Objective:** Destroy the opponent's **Main Tower** (or hold the tower advantage when the timer expires) while defending your own **Left**, **Right**, and **Main** towers.
* **Arena Layout:**
  * Two vertical lanes (`Left` and `Right`) divided by a central river (`River_Water`) and connected via two bridges (`Bridge_Left`, `Bridge_Right`).
  * Ground units navigate through the nearest bridge when crossing the river, while air units (`Drone`) fly directly over the water.
* **Deck & Mana System:**
  * Select cards from `DeckPanel` using mana regenerated over time.
  * Deploy units onto valid arena positions or cast area-of-effect spells at target coordinates.

## Cards & Roster

| Name | ID | Cost | Type | Category / Targets | Key Stats & Behavior |
| :--- | :--- | :---: | :--- | :--- | :--- |
| **Warrior** | `warrior` | `3` | Troop | Ground -> Ground, Building | Melee frontline unit (`1766 HP`, `202 DMG`, `0.85` speed, `1.2s` interval) |
| **Archer** | `archer` | `3` | Troop | Ground -> Ground, Air, Building | Ranged unit firing arrows (`600 HP`, `220 DMG`, `0.75` speed, `1.5` range, `7.5` proj. speed) |
| **Golem** | `golem` | `5` | Troop | Ground -> Building | Heavy siege tank (`4000 HP`, `250 DMG`, `0.45` speed, `0.9` range, `1.5s` interval) |
| **Drone** | `drone` | `4` | Troop | Air -> Ground, Building | Flying ranged unit crossing water directly (`850 HP`, `300 DMG`, `0.95` speed, `1.2` range, `8.0` proj. speed) |
| **Fireball** | `fireball` | `4` | Spell | Area Damage | Deals `700` burst damage within a `2.2` radius |
| **Heal** | `heal` | `3` | Spell | Area Heal | Restores `500` HP within a `2.5` radius |

## Project Structure

* **`Assets/Scripts/`**
  * `GameManager.cs` - match flow, timer, mana regeneration, win/loss conditions.
  * `DeckManager.cs` - card hand management, active card selection, deployment and spell casting.
  * `Unit.cs` - combat logic, target acquisition, bridge pathfinding, health management, and frame animations.
  * `Tower.cs` - player and enemy side towers and main cores, health, and defensive attacks.
  * `Projectile.cs` - ranged projectile movement, collision, and damage application.
  * `Spell.cs` - area-of-effect damage and healing spell logic.
  * `HealthBar.cs` - world/UI health bar rendering and proportional fill updates.
  * `Visuals.cs` & `Audio.cs` - visual effects and sound playback.
  * `CameraAspect.cs` - vertical camera framing and aspect ratio handling.
  * `Data.cs` - card definitions (`CardInfo`), enums (`CardType`, `SpellType`, `TargetCategory`), and shared data models.
* **`Assets/Scenes/`** - `ArcaneTowers.unity` main gameplay scene (`Arena`, `Towers`, `GameManager`, `UI / Canvas`, `EventSystem`).
* **`Assets/Prefabs/`**, **`Assets/Sprites/`**, **`Assets/Audio/`**, **`Assets/Editor/`** - prefabs, unit/card/projectile sprites, sound effects, and scene builder utilities.

## Running the Project

1. Open **Unity Hub** and launch the project with **Unity `6000.6.7f1`**.
2. Open `Assets/Scenes/ArcaneTowers.unity` (verify it is included in **File -> Build Settings / Build Profiles**).
3. Press **Play** in the Unity Editor to test in **Game** view, or build a standalone Windows executable via **File -> Build Settings -> Build**.
