using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Wordbound.Core;

namespace Wordbound
{
    /// <summary>
    /// The heart of Wordbound: press Enter, time slows down, type an English word (or a phrase like
    /// "fierce blaze"), press Enter again to cast it. Right-click recasts the last phrase.
    /// </summary>
    [RequireComponent(typeof(Mana), typeof(Health), typeof(StatusEffects))]
    public class WordCaster : MonoBehaviour
    {
        [Header("Typing focus")]
        [Tooltip("Game speed while typing. Low enough to think, high enough to stay tense.")]
        [Range(0.05f, 1f)] public float typingTimeScale = 0.2f;
        [Tooltip("Real seconds you can type before the spell casts itself.")]
        public float typingWindowSeconds = 6f;
        public int maxCharacters = 40;

        [Header("Counters")]
        [Tooltip("Enemies telegraphing within this range can be countered by your word.")]
        public float counterRange = 14f;

        [Tooltip("Optional pet companion. Same-element spells resonate.")]
        public PetCompanion companion;

        public bool IsTyping { get; private set; }
        public string Buffer => _buffer;
        public SpellResult Preview { get; private set; }
        public string LastPhrase { get; private set; }
        public float TypingTimeLeft => IsTyping ? Mathf.Max(0f, _typingDeadline - Time.realtimeSinceStartup) : 0f;
        public float TypingWindowTotal => typingWindowSeconds + (_buffs != null ? _buffs.TypingWindowBonus : 0f);

        string _buffer = "";
        float _typingDeadline;
        int _openedFrame;
        float _defaultFixedDelta;
        Mana _mana;
        Health _health;
        StatusEffects _status;
        PlayerBuffs _buffs;
        PlayerController _controller;

        void Awake()
        {
            _mana = GetComponent<Mana>();
            _health = GetComponent<Health>();
            _status = GetComponent<StatusEffects>();
            _buffs = GetComponent<PlayerBuffs>();
            _controller = GetComponent<PlayerController>();
            _defaultFixedDelta = Time.fixedDeltaTime;
        }

        void OnEnable()
        {
            if (Keyboard.current != null) Keyboard.current.onTextInput += OnTextInput;
        }

        void OnDisable()
        {
            if (Keyboard.current != null) Keyboard.current.onTextInput -= OnTextInput;
            if (IsTyping) CloseTyping();
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb == null || _health.IsDead || ChallengeSession.IsOpen) return;

            if (!IsTyping)
            {
                if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.tabKey.wasPressedThisFrame)
                    OpenTyping();
                else if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame && !string.IsNullOrEmpty(LastPhrase))
                    TryCast(LastPhrase, isRecast: true);
                return;
            }

            if (Time.frameCount == _openedFrame) return;

            if (kb.escapeKey.wasPressedThisFrame)
            {
                CloseTyping();
                return;
            }
            if (kb.backspaceKey.wasPressedThisFrame && _buffer.Length > 0)
            {
                _buffer = _buffer.Substring(0, _buffer.Length - 1);
                RefreshPreview();
            }
            if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame
                || Time.realtimeSinceStartup >= _typingDeadline)
            {
                string phrase = _buffer;
                CloseTyping();
                if (!string.IsNullOrWhiteSpace(phrase)) TryCast(phrase, isRecast: false);
            }
        }

        void OnTextInput(char c)
        {
            if (!IsTyping || Time.frameCount == _openedFrame) return;
            if (char.IsControl(c)) return; // Enter, Backspace, Tab are handled as keys
            if (!(char.IsLetter(c) || c == ' ' || c == '\'' || c == '-')) return;
            if (_buffer.Length >= maxCharacters) return;
            if (c == ' ' && (_buffer.Length == 0 || _buffer.EndsWith(" "))) return;
            _buffer += c;
            RefreshPreview();
        }

        public void OpenTyping()
        {
            if (IsTyping) return;
            IsTyping = true;
            _buffer = "";
            Preview = null;
            _openedFrame = Time.frameCount;
            _typingDeadline = Time.realtimeSinceStartup + TypingWindowTotal;
            Time.timeScale = typingTimeScale;
            Time.fixedDeltaTime = _defaultFixedDelta * typingTimeScale;
        }

        public void CloseTyping()
        {
            IsTyping = false;
            if (!ChallengeSession.IsOpen)
            {
                Time.timeScale = 1f;
                Time.fixedDeltaTime = _defaultFixedDelta;
            }
        }

        void RefreshPreview() => Preview = VocabularyService.Engine.Evaluate(_buffer, BuildModifiers());

        CastModifiers BuildModifiers()
        {
            return new CastModifiers
            {
                PowerMultiplier = _status.SpellPowerMultiplier * (_buffs != null ? _buffs.PowerMultiplier : 1f),
                ForgiveTypos = _buffs != null && _buffs.grammarCharges > 0,
                DoubleSynonymBonus = _buffs != null && _buffs.SynonymScroll,
                CompanionElement = companion != null ? companion.element : (Element?)null,
            };
        }

        /// <summary>Evaluate, pay and cast a phrase. Returns the result (check Success).</summary>
        public SpellResult TryCast(string phrase, bool isRecast)
        {
            var engine = VocabularyService.Engine;
            var spell = engine.Evaluate(phrase, BuildModifiers());

            if (!spell.Success)
            {
                MessageFeed.Post(spell.FizzleReason, MessageFeed.Bad);
                if (spell.ParseStatus == ParseStatus.UnknownWord) SuggestSimilar(phrase);
                return spell;
            }
            if (!_mana.TrySpend(spell.ManaCost))
            {
                MessageFeed.Post($"Not enough mana for '{spell.DisplayPhrase}' ({spell.ManaCost:0}). Short words cost less!", MessageFeed.Bad);
                return spell;
            }

            var update = engine.Commit(spell);
            LastPhrase = spell.DisplayPhrase;
            if (spell.SpellingCorrections.Count > 0 && _buffs != null && _buffs.grammarCharges > 0) _buffs.grammarCharges--;

            var aim = _controller != null ? _controller.AimPoint : transform.position + transform.forward * 5f;
            SpellEffects.Execute(spell, gameObject, aim);
            ResolveCounters(spell);
            AnnounceCast(spell, update, isRecast);
            if (update.NewlyDiscovered || update.MasteryIncreased) VocabularyService.SaveJournal();
            return spell;
        }

        void ResolveCounters(SpellResult spell)
        {
            var db = VocabularyService.Database;
            foreach (var enemy in new List<EnemyBrain>(EnemyBrain.Active))
            {
                if (!enemy.IsTelegraphing || enemy.CurrentAttackWord == null) continue;
                if (Vector3.Distance(enemy.transform.position, transform.position) > counterRange) continue;
                var kind = CounterJudge.Judge(spell, enemy.CurrentAttackWord, db);
                if (kind == CounterKind.None) continue;
                string enemyWord = enemy.CurrentAttackWord.Word;
                Element enemyElement = enemy.CurrentAttackWord.Element;
                enemy.Counter(kind, spell);
                if (kind == CounterKind.Antonym)
                    MessageFeed.Post($"PERFECT COUNTER! '{spell.Core.Word}' is the opposite of '{enemyWord}'.", MessageFeed.Good);
                else
                    MessageFeed.Post($"Counter! {spell.Element} beats {enemyElement}.", MessageFeed.Good);
            }
        }

        void AnnounceCast(SpellResult spell, JournalUpdate update, bool isRecast)
        {
            var color = Prim.ElementColor(spell.Element);
            WorldLabels.Spawn(transform.position + Vector3.up * 2.6f, spell.DisplayPhrase.ToUpperInvariant(), color);

            foreach (var fix in spell.SpellingCorrections)
                MessageFeed.Post($"Spelling: {fix}", MessageFeed.Learn, 6f);
            foreach (var b in spell.Bonuses)
                MessageFeed.Post(b, MessageFeed.Good);

            if (update.NewlyDiscovered)
            {
                string line = $"{spell.Core.Word} ({spell.Core.PartOfSpeech}): {spell.Core.Definition}";
                if (_buffs != null && _buffs.Translating)
                {
                    string t = VocabularyService.TranslationOf(spell.Core);
                    if (t != null) line += $"  [{t}]";
                }
                MessageFeed.Post(line, MessageFeed.Learn, 8f);
            }
            if (update.MasteryIncreased)
                MessageFeed.Post($"Mastery up! '{spell.Core.Word}' is now level {update.Mastery}.", MessageFeed.Learn);
        }

        void SuggestSimilar(string phrase)
        {
            // Nudge towards real spell words that start the same way, without giving the answer away.
            var tokens = WordText.Tokenize(phrase);
            if (tokens.Count == 0) return;
            string t = tokens[tokens.Count - 1];
            if (t.Length < 2) return;
            var hits = VocabularyService.Database.Where(e => e.Word.StartsWith(t.Substring(0, 2)));
            if (hits.Count == 0) return;
            var names = new List<string>();
            foreach (var h in hits) { if (names.Count >= 3) break; names.Add(h.Word); }
            MessageFeed.Post("Words with magic: " + string.Join(", ", names), MessageFeed.Hint);
        }
    }
}
