# Bellkeeper: Game Design Document

**Studio:** Greybox Games · **Version:** 0.1 · **Status:** pre-prototype. All numbers are starting values to tune.

## 1. Overview

| | |
|---|---|
| Genre | Third-person wave-survival roguelike |
| Setting | Slavic forest myth, endless days and nights |
| Platform | PC (Steam), keyboard/mouse and gamepad |
| Run | Endless, ends on death or shrine destruction |
| Scope | Small commercial release |

**Pitch:** You keep the last bell in a haunted forest. Its toll makes you stronger, but everything in the dark hears it.

## 2. Pillars

1. **You choose the danger.** The bell is the difficulty control.
2. **Movement and timing are the skills.** Aiming is automatic; positioning and ability use are not.
3. **A readable swarm.** Threats are clear by silhouette and sound, even in crowds.

## 3. Core loop

1. Fight and kite waves in the clearing.
2. Collect embers from fallen enemies and level up (pick 1 of 3 upgrades).
3. Return to the shrine and ring the bell when you dare.
4. Survive the bigger wave, earn better rewards, repeat.
5. Die, bank Ash, unlock things, start again.

## 4. The bell and Dread

- Ringing: hold for 1.5 s at the shrine. You are vulnerable while doing it.
- Reward: 15 s of +30% damage and faster cooldowns.
- Cost: **Dread** rises by 1 and never drops during the run.
- Dread also rises by 1 every 90 s, so never ringing is not safe.
- Higher Dread: more enemies, new types, tougher stats, better upgrade odds.
- Bell cooldown: 30 s.
- **Score:** highest Dread survived, then time.

### Day and night

One cycle lasts 5 minutes and repeats until the run ends.

| Phase | Length | What happens |
|---|---|---|
| Day | 120 s | Few enemies. Collect leftover embers and reposition. |
| Dusk | 15 s | Warning: light fades, birds fall silent. |
| Night | 150 s | Full waves. Special enemies and bosses appear. |
| Dawn | 15 s | Spawning stops, remaining enemies weaken. |

- The 90 s Dread timer runs only at night.
- The bell can be rung in any phase. A day ring still raises Dread, which makes the next night harder.
- A boss that is due arrives at the next nightfall.
- Day is a breather, but needs enough to do (embers, repositioning) that it is not downtime.

## 5. Combat

Abilities target automatically. The player decides when to use them.

| Slot | Keyboard/mouse | Gamepad | Behaviour |
|---|---|---|---|
| Basic attack | automatic | automatic | Hits nearest enemy |
| Ability 1 | Left click | RB | Short cooldown |
| Ability 2 | Right click | RT | Medium cooldown |
| Ability 3 | Q | LB | Long cooldown, clears space |
| Ring bell | Hold E | Hold north button | At shrine only |

**Healing:** only through upgrades and drops. The shrine does not heal.

Gamepad bindings must be checked against the controller package.

**First abilities (8 for release, 3 equipped):** Iron Sickle (arc slash), Salt Ring (barrier), Ember Lantern (burning area), Rowan Spikes (line of roots), Ash Step (dash), Crow Swarm (seeking damage), Frost Breath (slow cone), Toll Wave (knockback blast).

## 6. Enemies

| Enemy | Role | From Dread |
|---|---|---|
| Upyr | Basic chaser | 1 |
| Drekavac | Small, fast swarm | 3 |
| Kikimora | Goes for the shrine | 5 |
| Bolotnik | Slow swamp tank | 7 |
| Rusalka | Ranged, slows you | 9 |
| Strzyga | Leaping attacker | 12 |

**Bosses:** Leshy and Vodyanoy, alternating every 5 Dread with scaling stats.

**Movement:** simple steering toward the target plus separation. Revisit NavMesh if the arena gets walls or height.

## 7. Progression

**Within a run:** embers give levels. About 20 upgrades: ability modifiers, stats, and bell effects (longer buff, faster ringing).

**Between runs:** Ash, earned from Dread reached and bosses killed.
- **Unlocks:** new abilities and keepers (release: 2 keepers with different basic attacks).
- **Permanent stats:** health, move speed, pickup range. Small and capped, so skill still decides the score.

## 8. Arena, camera and art

- One forest clearing, about 60 x 60 m, shrine in the middle, few obstacles.
- Orbit camera, higher and further back than default to read crowds.
- Low-poly with distinct enemy silhouettes and warm light for the shrine and embers.
- The skybox, sun angle, ambient light and fog blend between warm day and dark blue night.
- Audio: the toll is the signature sound; each special enemy has a warning cue.

## 9. Technical notes

- Unity 6, URP, Input System. `com.greyboxgames.playercontroller` stays unchanged; customise through prefab variants.
- Game scripts live in `Assets/_Project/Scripts/Gameplay`, one component per file.
- `Health`, `EnemyChaser`, `WaveSpawner`, `AutoAim`, `PlayerAttack`, then `Shrine`, `Bell`, `DreadSystem`, `EmberPickup`, `DayNightCycle` (owns time and phase changes), `DayNightLighting` (visuals only), `AbilitySlots`, `AbilityInputReader`.
- Pool enemies and pickups. Reset statics, since Domain Reload is disabled.

## 10. Milestones

1. **Fun test:** capsules, auto-attack, chasers, health, shrine, bell, Dread. Question: is choosing when to ring fun? Day and night can wait until this works.
2. **Combat:** three manual abilities, embers, level-ups.
3. **Vertical slice:** art style, three enemy types, one boss.
4. **Content and meta:** full roster, unlocks, saving.
5. **Release:** Steam page early, demo, leaderboard, polish.

## 11. Open questions

- What does the shrine's destruction look like, and can it be repaired?
- Can abilities be swapped during a run, or only chosen before it?
- Is jumping useful in combat?
- Should nights get longer as the run goes on?
- Do permanent stats count on the leaderboard?
- Is the name "Bellkeeper" available on Steam?
