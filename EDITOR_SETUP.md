# Editor Setup — Milestone 1

Follow this top to bottom when you're at your PC. At the end you'll have two
placeholder animals (capsules) running and jumping around a toon-shaded greybox
room in split-screen — **no asset pack needed yet**. Section 8 covers swapping
in real dog/cat models later.

Estimated time: 45–60 minutes.

---

## 1. Install Unity

1. Install **Unity Hub** from unity.com/download.
2. In the Hub: **Installs → Install Editor → Unity 6 LTS** (version looks like
   `6000.0.x`; pick the latest `6000.0` — avoid `6.1`/`6.2` tech releases).
3. Include the build support module for your OS (Windows or Mac). Nothing else
   is needed.

## 2. Create the project and merge it into this repo

Unity Hub wants an empty folder for new projects, and this repo already has
files in it, so we create the project elsewhere and move it in:

1. Clone this repo to your PC and check out branch
   `claude/dog-cat-coop-game-qk05r3` (or download it from GitHub).
2. Unity Hub → **New project** → template **Universal 3D** (this is URP —
   no manual URP setup needed). Name it `ImpoundedTemp`, create it anywhere
   (e.g. Desktop). Let it open once, then **close Unity**.
3. In your file explorer, move these three folders **from** `ImpoundedTemp`
   **into the repo folder** (the one containing `DESIGN.md`):
   - `Assets` — when asked to merge with the existing `Assets` folder, say
     yes/merge. Nothing gets overwritten; the repo only has `Assets/_Game`.
   - `Packages`
   - `ProjectSettings`
4. Delete the leftover `ImpoundedTemp` folder.
5. Unity Hub → **Add → Add project from disk** → select the repo folder →
   open it. First open takes a few minutes (it rebuilds the Library folder —
   that's normal and it's gitignored).
6. Check the Console (`Window → General → Console`): my scripts should compile
   with no errors. If there are errors, copy them to me.

## 3. Verify packages & input handling

1. `Window → Package Manager` → dropdown top-left set to **In Project**.
   Confirm **Input System** is listed (the Universal 3D template includes it).
   If not: switch dropdown to Unity Registry, find Input System, Install.
2. `Edit → Project Settings → Player → Other Settings → Configuration →
   Active Input Handling` → set to **Input System Package (New)**. Unity
   restarts the editor — that's expected.
3. (Skippable until Milestone 3) Yarn Spinner: `Window → Package Manager →
   + → Add package from git URL…` →
   `https://github.com/YarnSpinnerTool/YarnSpinner-Unity.git`

## 4. Create the scene and greybox room

1. In the Project window go to `Assets/_Game/Scenes` (create the folder if the
   editor didn't pick it up: right-click `_Game → Create → Folder`).
2. `File → New Scene` → Basic (URP) → `File → Save As` →
   `Assets/_Game/Scenes/Act1_Pound.unity`.
3. **Delete the Main Camera** from the Hierarchy. (The game creates both
   split-screen cameras from code — a leftover camera will fight them.)
4. Build the room out of scaled cubes (`GameObject → 3D Object → Cube`), using
   the Inspector to set exact Position/Scale:

   | Object (rename it) | Position (x,y,z) | Scale (x,y,z) |
   |---|---|---|
   | Floor | 0, -0.5, 0 | 20, 1, 14 |
   | Wall_N | 0, 1.5, 7 | 20, 3, 0.3 |
   | Wall_S | 0, 1.5, -7 | 20, 3, 0.3 |
   | Wall_E | 10, 1.5, 0 | 0.3, 3, 14 |
   | Wall_W | -10, 1.5, 0 | 0.3, 3, 14 |
   | Crate_1 | 3, 0.5, 2 | 1, 1, 1 |
   | Crate_2 | -4, 0.75, -3 | 1.5, 1.5, 1.5 |
   | Ledge | 7, 1, 5 | 4, 2, 2 |

   Tidy tip: create an empty GameObject `Room` at (0,0,0) and drag all of these
   into it.
5. Select the **Directional Light**: set Rotation to `(45, -35, 0)` and Color
   to a warm near-white — hex `FFE8C9`. Intensity `1.2`.

## 5. Toon materials

1. In `Assets/_Game/Materials`: right-click → `Create → Material`. In the
   Inspector, set its **Shader** (dropdown at the top) to `Impounded/ToonLit`.
2. Make these materials (set **Base Color**; leave other sliders at defaults):

   | Material | Base Color (hex) | For |
   |---|---|---|
   | M_Floor | `C9B8A8` | Floor |
   | M_Walls | `E8DCC8` | All four walls |
   | M_Crate | `C77B3F` | Crates + Ledge |
   | M_Dog | `8A5A2B` | Dog capsule |
   | M_Cat | `8E9BB5` | Cat capsule |

3. Drag each material onto its objects in the Scene view.
4. If a material renders **magenta**, the shader failed to compile — copy the
   error from the Console to me.

## 6. Dog & Cat prefabs (placeholder capsules)

Do this once for the **Dog**, then repeat for the **Cat** with the noted
differences.

1. `GameObject → Create Empty`, rename to `Dog`, set Position `(0, 0, 0)`.
2. Right-click `Dog` → `3D Object → Capsule`, rename to `Visual`.
   - Set Visual's Position to `(0, 0.5, 0)` and Scale to `(0.5, 0.5, 0.5)`.
   - **Remove Visual's Capsule Collider** (right-click the component →
     Remove Component) — the CharacterController below handles collision.
   - Drag `M_Dog` onto it.
   - Optional snout so you can see which way it faces: right-click `Visual` →
     `3D Object → Cube`, scale `(0.4, 0.4, 0.6)`, position `(0, 0.5, 0.5)`.
3. Select the root `Dog` object and Add Component (Inspector button) ×4:
   - **Character Controller** — set Center `(0, 0.55, 0)`, Radius `0.3`,
     Height `1.0`.
   - **Player Input** — set **Actions** to `AnimalControls` (drag from
     `Assets/_Game/Input`), **Default Map** = `Gameplay`.
   - **Animal Controller** (my script) — leave defaults for the dog.
   - **Animal Animator** (my script) — leave defaults.
4. Drag the `Dog` object from the Hierarchy into `Assets/_Game/Prefabs`
   (creates the prefab), then **delete it from the Hierarchy**.
5. Repeat for `Cat` with these differences:
   - Visual scale `(0.4, 0.4, 0.4)`, position `(0, 0.4, 0)`, material `M_Cat`.
   - Character Controller: Center `(0, 0.45, 0)`, Radius `0.25`, Height `0.8`.
   - Animal Controller values: **Move Speed `5.5`**, **Jump Height `2.4`**
     (the cat's high jump — the dog stays at `1.2`).

## 7. Wire the bootstrap and press Play

1. `GameObject → Create Empty` → rename `CoopBootstrap`, position `(0, 0, 0)`.
2. Add Component → **Coop Bootstrap** (my script). Assign:
   - **Dog Prefab** → `Assets/_Game/Prefabs/Dog`
   - **Cat Prefab** → `Assets/_Game/Prefabs/Cat`
3. Spawn points: `GameObject → Create Empty` ×2, named `DogSpawn` at
   `(-2, 0.1, 0)` and `CatSpawn` at `(2, 0.1, 0)`. Drag them into the
   Bootstrap's **Dog Spawn** / **Cat Spawn** slots.
4. Save the scene. **Press Play.**

Expected result: vertical split-screen — dog on the left half, cat on the
right, each with its own follow camera.

**Controls**

| | Player 1 (Dog) | Player 2 (Cat) |
|---|---|---|
| Move | WASD | Arrow keys |
| Jump | Space | Right Ctrl (or Numpad 0) |
| Interact (M2, does nothing yet) | E | Right Shift |
| Gamepads | Left stick / South button (A/×) | same, pad 2 |

Device rules (automatic): 2 gamepads → one each; 1 gamepad → P1 gets it, P2 on
arrows; none → shared keyboard as above. The cat should clearly out-jump the
dog — it can reach the Ledge, the dog can't.

If anything misbehaves, copy the Console output and describe what you saw.

## 8. Later — swapping in the real animal pack

When you buy a pack (polyperfect Low Poly Animated Animals, or makemakex
Cat/Dog):

1. Import it via `Window → Package Manager → My Assets`.
2. Open the Dog prefab (double-click it in `_Game/Prefabs`), delete the
   `Visual` capsule, and drag the pack's dog model in as a child at
   `(0, 0, 0)` — facing +Z (the blue axis). Scale it to roughly capsule size.
3. Create an **Animator Controller** at `Assets/_Game/Animations/AC_Dog`:
   - Parameters: `Speed` (Float), `Grounded` (Bool), `Jump` (Trigger).
   - A blend tree on `Speed` (0 = idle clip, 0.5 = walk, 1 = run) and a jump
     state triggered by `Jump`. I'll write exact click-by-click steps once you
     tell me the pack's actual clip names.
4. Assign `AC_Dog` to the model's **Animator** component. My `AnimalAnimator`
   finds it automatically — no other wiring.
5. Repeat for the cat. Adjust the Character Controller capsule to hug the
   model (dogs are long — that's fine, keep the radius generous).
