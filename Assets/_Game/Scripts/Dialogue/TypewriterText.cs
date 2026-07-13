using System;
using TMPro;
using UnityEngine;

namespace Impounded
{
    /// <summary>
    /// Reveals a TMP text one character at a time and fires an event per
    /// revealed character — AnimalesePresenter hooks that event to play voice
    /// blips in sync with the reveal.
    /// </summary>
    public class TypewriterText : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;
        [SerializeField] private float charactersPerSecond = 28f;

        public event Action<char> CharacterRevealed;
        public bool IsRevealing { get; private set; }

        private string current = "";
        private float revealTimer;
        private int visibleCount;

        public void StartReveal(string line)
        {
            current = line ?? "";
            text.text = current;
            text.maxVisibleCharacters = 0;
            visibleCount = 0;
            revealTimer = 0f;
            IsRevealing = current.Length > 0;
        }

        public void SkipToEnd()
        {
            visibleCount = current.Length;
            text.maxVisibleCharacters = visibleCount;
            IsRevealing = false;
        }

        public void Clear()
        {
            current = "";
            text.text = "";
            text.maxVisibleCharacters = 0;
            visibleCount = 0;
            IsRevealing = false;
        }

        private void Update()
        {
            if (!IsRevealing)
                return;

            revealTimer += Time.deltaTime * charactersPerSecond;
            int target = Mathf.Min(current.Length, Mathf.FloorToInt(revealTimer));
            while (visibleCount < target)
            {
                char revealed = current[visibleCount];
                visibleCount++;
                text.maxVisibleCharacters = visibleCount;
                CharacterRevealed?.Invoke(revealed);
            }

            if (visibleCount >= current.Length)
                IsRevealing = false;
        }
    }
}
