using System;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Yarn.Unity;

namespace Impounded
{
    [Serializable]
    public class SpeakerVoice
    {
        public string characterName;
        public float basePitch = 1f;
        [Range(0f, 0.3f)] public float pitchJitter = 0.07f;
        public float vowelPitchScale = 1.2f;
    }

    /// <summary>
    /// Yarn Spinner dialogue presenter: shows the speaker name, reveals the
    /// line with a typewriter effect, and plays animalese blips per letter
    /// using each speaker's voice profile. Any player can hurry a line to full
    /// reveal and advance it with their Jump/Interact button.
    /// If the Speaker Voices list is left empty, sensible Dog/Cat defaults are
    /// created at runtime.
    /// </summary>
    public class AnimalesePresenter : DialoguePresenterBase
    {
        [SerializeField] private CanvasGroup dialogueBox;
        [SerializeField] private TMP_Text speakerLabel;
        [SerializeField] private TypewriterText typewriter;
        [SerializeField] private AnimaleseVoice voice;
        [SerializeField] private List<SpeakerVoice> speakerVoices = new List<SpeakerVoice>();

        private SpeakerVoice currentVoice;
        private int lastAdvanceFrame = -1;

        private void Awake()
        {
            if (speakerVoices.Count == 0)
            {
                speakerVoices.Add(new SpeakerVoice { characterName = "Dog", basePitch = 0.62f, pitchJitter = 0.06f, vowelPitchScale = 1.18f });
                speakerVoices.Add(new SpeakerVoice { characterName = "Cat", basePitch = 1.35f, pitchJitter = 0.09f, vowelPitchScale = 1.25f });
            }

            typewriter.CharacterRevealed += OnCharacterRevealed;
            SetBoxVisible(false);
        }

        private void OnDestroy()
        {
            if (typewriter != null)
                typewriter.CharacterRevealed -= OnCharacterRevealed;
        }

        private void OnCharacterRevealed(char letter)
        {
            if (currentVoice != null && voice != null)
                voice.PlayBlip(letter, currentVoice.basePitch, currentVoice.pitchJitter, currentVoice.vowelPitchScale);
        }

        private void SetBoxVisible(bool visible)
        {
            dialogueBox.alpha = visible ? 1f : 0f;
        }

        public override YarnTask OnDialogueStartedAsync()
        {
            SetBoxVisible(true);
            return YarnTask.CompletedTask;
        }

        public override YarnTask OnDialogueCompleteAsync()
        {
            SetBoxVisible(false);
            typewriter.Clear();
            return YarnTask.CompletedTask;
        }

        public override async YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
        {
            string speaker = line.CharacterName ?? "";
            currentVoice = FindVoice(speaker);
            speakerLabel.text = speaker;
            typewriter.StartReveal(line.TextWithoutCharacterName.Text);

            while (typewriter.IsRevealing)
            {
                if (token.NextLineToken.IsCancellationRequested || AdvancePressed())
                    typewriter.SkipToEnd();
                await YarnTask.Yield();
            }

            while (!AdvancePressed() && !token.NextLineToken.IsCancellationRequested)
                await YarnTask.Yield();
        }

        public override YarnTask<DialogueOption> RunOptionsAsync(DialogueOption[] dialogueOptions, CancellationToken cancellationToken)
        {
            // No player choices in Impounded's dialogue (yet).
            return YarnTask.FromResult<DialogueOption>(null);
        }

        private SpeakerVoice FindVoice(string speaker)
        {
            foreach (SpeakerVoice candidate in speakerVoices)
            {
                if (string.Equals(candidate.characterName, speaker, StringComparison.OrdinalIgnoreCase))
                    return candidate;
            }
            return new SpeakerVoice { characterName = speaker };
        }

        private bool AdvancePressed()
        {
            if (Time.frameCount == lastAdvanceFrame)
                return false;

            bool pressed = false;
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                pressed = keyboard.spaceKey.wasPressedThisFrame
                       || keyboard.enterKey.wasPressedThisFrame
                       || keyboard.eKey.wasPressedThisFrame
                       || keyboard.rightCtrlKey.wasPressedThisFrame
                       || keyboard.rightShiftKey.wasPressedThisFrame;
            }

            if (!pressed)
            {
                foreach (Gamepad pad in Gamepad.all)
                {
                    if (pad.buttonSouth.wasPressedThisFrame || pad.buttonWest.wasPressedThisFrame)
                    {
                        pressed = true;
                        break;
                    }
                }
            }

            if (pressed)
                lastAdvanceFrame = Time.frameCount;
            return pressed;
        }
    }
}
