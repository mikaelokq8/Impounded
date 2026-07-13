using UnityEngine;
using UnityEngine.InputSystem;

namespace Impounded
{
    /// <summary>
    /// Deterministic two-player setup — Impounded is always exactly two players,
    /// so there is no "press to join" flow. On Start this spawns the dog (player 1,
    /// left screen) and the cat (player 2, right screen), assigns devices, and
    /// creates both split-screen cameras from code.
    ///
    /// Device assignment:
    ///   2+ gamepads → one each.
    ///   1 gamepad   → player 1 gets it, player 2 gets keyboard (arrows).
    ///   0 gamepads  → shared keyboard: P1 = WASD + Space, P2 = arrows + Right Ctrl.
    /// </summary>
    public class CoopBootstrap : MonoBehaviour
    {
        [Header("Player prefabs (need PlayerInput + AnimalController)")]
        [SerializeField] private GameObject dogPrefab;
        [SerializeField] private GameObject catPrefab;

        [Header("Spawn points (optional — falls back to this object's position)")]
        [SerializeField] private Transform dogSpawn;
        [SerializeField] private Transform catSpawn;

        private const string SchemeKeyboardP1 = "KeyboardP1";
        private const string SchemeKeyboardP2 = "KeyboardP2";
        private const string SchemeGamepad = "Gamepad";

        private void Start()
        {
            if (dogPrefab == null || catPrefab == null)
            {
                Debug.LogError("CoopBootstrap: assign both Dog and Cat prefabs in the inspector.", this);
                return;
            }

            SpawnPlayer(dogPrefab, dogSpawn, playerIndex: 0);
            SpawnPlayer(catPrefab, catSpawn, playerIndex: 1);
        }

        private void SpawnPlayer(GameObject prefab, Transform spawn, int playerIndex)
        {
            string scheme;
            InputDevice device;
            var gamepads = Gamepad.all;
            if (gamepads.Count > playerIndex)
            {
                scheme = SchemeGamepad;
                device = gamepads[playerIndex];
            }
            else
            {
                scheme = playerIndex == 0 ? SchemeKeyboardP1 : SchemeKeyboardP2;
                device = Keyboard.current;
                if (device == null)
                {
                    Debug.LogError($"CoopBootstrap: no keyboard or gamepad available for player {playerIndex + 1}.", this);
                    return;
                }
            }

            PlayerInput playerInput = PlayerInput.Instantiate(prefab, playerIndex, scheme, -1, device);
            playerInput.neverAutoSwitchControlSchemes = true;
            playerInput.name = $"{prefab.name} (P{playerIndex + 1})";

            Vector3 position = spawn != null ? spawn.position : transform.position + Vector3.right * (playerIndex * 2f - 1f);
            Quaternion rotation = spawn != null ? spawn.rotation : Quaternion.identity;

            var controller = playerInput.GetComponent<AnimalController>();
            if (controller == null)
            {
                Debug.LogError($"CoopBootstrap: prefab '{prefab.name}' is missing an AnimalController component.", this);
                return;
            }
            controller.TeleportTo(position, rotation);

            // Player 1 renders to the left half, player 2 to the right.
            Rect viewport = playerIndex == 0 ? new Rect(0f, 0f, 0.5f, 1f) : new Rect(0.5f, 0f, 0.5f, 1f);
            FollowCamera cam = FollowCamera.Create($"Camera P{playerIndex + 1}", playerInput.transform, viewport, withAudioListener: playerIndex == 0);
            controller.SetCamera(cam.transform);
        }
    }
}
