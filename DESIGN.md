# Impounded — Design Document

A cute 3D split-screen local co-op game for two players, inspired by the
interdependent co-op of It Takes Two. Deliberately small — roughly two hours
of play — aimed at an eventual Steam release. Story-driven and character-led,
not systems-heavy.

## Story

A dog and a cat are impounded together. Across three acts they:

1. **Act 1 — The Pound:** build trust with each other.
2. **Act 2 — The Escape:** break out of the pound together.
3. **Act 3 — The Way Home:** find their way back to their separate families.

The trust-building is the point: cooperation is both the core mechanic and
the emotional arc. The two animals start out wary of each other and end as
friends who must eventually part ways.

## Characters & co-op design

Two playable characters with asymmetric abilities, so progress always needs
both players:

| Ability | Cat | Dog |
|---|---|---|
| Climb (walls, shelves, fences) | ✅ | — |
| Squeeze through gaps / bars | ✅ | — |
| High jump | ✅ | — |
| Dig (under fences, in dirt patches) | — | ✅ |
| Shove / push heavy objects | — | ✅ |
| Carry objects in mouth | — | ✅ |
| Bark (trigger switches, distract NPCs) | — | ✅ |

**Puzzle rule:** every co-op puzzle combines at least one cat ability with at
least one dog ability. Neither animal can ever solve a puzzle alone.

Example puzzle shapes:
- Dog shoves a crate against a wall → cat climbs it to reach a high ledge →
  cat knocks something down for the dog.
- Cat squeezes through cage bars → operates a latch from inside → dog carries
  the freed object away.
- Dog barks to distract a warden → cat sneaks past and climbs to open a path.
- Dog digs under a fence to reach an area the cat can't → retrieves an item →
  cat high-jumps it up to where it's needed.

## Art direction

Cute, stylized low-poly with a toon/cel shader and warm lighting. No hand
modelling — characters come from a pre-made low-poly animated dog + cat asset
pack (rigged, with Mecanim animations). "Cute" comes as much from the shader
and lighting as from the models:

- Toon/cel shading (stepped ramp lighting) with soft outlines.
- Warm, golden-hour key lighting; cool soft shadows.
- Saturated but gentle palette; rounded greybox shapes even in prototypes.

## Dialogue & voice

Scripted dialogue between the two animals, driven by **Yarn Spinner**. Lines
live in plain-text `.yarn` files authored in this repo.

Voices are "animalese" (Animal Crossing style): as each letter of a line is
revealed by the typewriter effect, a short pitched blip plays.

Animalese rules:
- One blip sample, re-pitched per speaker.
- Dog = lower base pitch, cat = higher base pitch.
- Small per-letter random pitch jitter.
- Vowels nudged to a different pitch than consonants.
- Spaces and punctuation are silent.
- Blips are throttled so fast text reveal doesn't machine-gun.

## Tech stack

- **Unity (LTS) with URP.**
- **New Input System**, configured for two-player local co-op with
  split-screen cameras.
- **Yarn Spinner** for dialogue.
- All gameplay code is C#; all editor wiring is done by hand following
  written instructions (division of labour below).

## Division of labour

Solo, semi-technical builder + Claude as primary developer:

- **Claude writes:** all C# scripts, all `.yarn` dialogue files, all docs,
  and exact step-by-step editor instructions for anything that needs the
  Unity editor.
- **Human does:** everything inside the Unity editor — creating the project,
  installing packages, importing the asset pack, wiring components, setting
  up Animators, laying out scenes.

Keep as much as possible in code; minimize fragile editor-side configuration.

## Scope — vertical slice only (v1)

Build Act 1 (the pound), starting with the narrowest possible milestone.
**Do not build the whole game.**

Out of scope for v1: combat, inventory, stats/progression, multiple levels,
save systems, menus.

See [ROADMAP.md](ROADMAP.md) for milestones.
