# Impounded — Roadmap

## Vertical slice (current focus)

**Status:** all code for Milestones 1–3 is written and in the repo; the
checkboxes below get ticked once each piece is wired up and verified in the
editor (see EDITOR_SETUP.md).

### Milestone 1 — Two animals in a room
Two playable animals moving around a greybox room in split-screen, with the
toon shader applied.

- [ ] Unity project set up (URP, Input System, Yarn Spinner installed)
- [ ] Dog + cat asset pack imported
- [ ] Third-person character controller (shared base, per-animal tuning)
- [ ] Two-player local co-op via PlayerInput (keyboard split + gamepads)
- [ ] Vertical split-screen cameras, one follow-cam per animal
- [ ] Greybox pound room (floor, walls, a few crates/cages)
- [ ] Toon/cel shader + warm lighting applied to everything
- [ ] Walk/run/idle/jump animations driven from the asset pack's Mecanim set

### Milestone 2 — One co-op interaction
One interaction that requires both animals to solve, per the puzzle rule
(one cat ability × one dog ability).

- [ ] Interaction system (proximity prompt + ability check)
- [ ] First abilities implemented: dog **shove**, cat **climb**
- [ ] Puzzle: dog shoves a crate to a wall; cat climbs it to reach a switch
      that opens a gate for both
- [ ] Simple feedback (gate opens, small camera/audio beat)

### Milestone 3 — First dialogue with animalese
One short scripted dialogue exchange between the animals via Yarn Spinner.

- [ ] Yarn Spinner dialogue runner wired into the scene
- [ ] Custom dialogue view with typewriter reveal
- [ ] Animalese voice: per-letter pitched blips (dog low, cat high, jitter,
      vowel/consonant split, silence on spaces/punctuation, throttling)
- [ ] First `.yarn` scene: the two animals meet in the pound
- [ ] Dialogue triggers on entering a zone / finishing the M2 puzzle

## Later (not now)

### Act 1 — The Pound (trust)
- 3–4 co-op puzzles cycling through the remaining ability pairs
  (dig×squeeze, bark×climb, carry×high-jump)
- Dialogue beats between puzzles tracing wary → warming → trusting
- Warden NPC as a light stealth/timing element (no fail-hard states)

### Act 2 — The Escape
- The breakout: chained puzzles under mild pressure
- Set-piece finale escaping the grounds

### Act 3 — The Way Home
- Journey levels (streets, park, suburbs)
- The bittersweet split: two homes, one goodbye
- Ending scene(s)

### Release polish (much later)
- Menus, pause, settings, remapping
- Save/checkpoint system
- Audio pass (music, ambience, SFX beyond blips)
- Steam integration, achievements, store page
