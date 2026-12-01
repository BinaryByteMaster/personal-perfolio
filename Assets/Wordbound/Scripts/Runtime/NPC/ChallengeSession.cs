using System;
using UnityEngine;
using Wordbound.Core;

namespace Wordbound
{
    /// <summary>
    /// A short run of vocabulary questions (Contract Demon, Contract Scroll). Pauses the game,
    /// shows the question, accepts typed or multiple-choice answers, and always shows the correct
    /// answer with its meaning after a mistake so every miss is still a learning moment.
    /// </summary>
    public class ChallengeSession : MonoBehaviour
    {
        public static ChallengeSession Current { get; private set; }
        public static bool IsOpen => Current != null;

        public Challenge Challenge { get; private set; }

        enum Phase { Asking, Feedback, Summary }

        string _title;
        int _total, _asked, _correct;
        int _minDifficulty, _maxDifficulty;
        float _timeLeft;
        string _answer = "";
        string _feedback = "";
        bool _lastWasCorrect;
        Phase _phase;
        Action<int> _onFinished;
        ChallengeGenerator _generator;
        GameObject _player;
        bool _focusField;

        public static ChallengeSession Begin(GameObject player, int questions, int minDifficulty, int maxDifficulty,
            string title, Action<int> onFinished)
        {
            if (IsOpen) return Current;
            var caster = player.GetComponent<WordCaster>();
            if (caster != null && caster.IsTyping) caster.CloseTyping();

            var go = new GameObject("Challenge Session");
            var s = go.AddComponent<ChallengeSession>();
            s._player = player;
            s._title = title;
            s._total = questions;
            s._minDifficulty = minDifficulty;
            s._maxDifficulty = maxDifficulty;
            s._onFinished = onFinished;
            s._generator = new ChallengeGenerator(VocabularyService.Database);
            Current = s;
            Time.timeScale = 0f;
            s.NextQuestion();
            return s;
        }

        public void AddTime(float seconds) => _timeLeft += seconds;

        void NextQuestion()
        {
            if (_asked >= _total)
            {
                _phase = Phase.Summary;
                return;
            }
            Challenge = _generator.Next(_minDifficulty, _maxDifficulty);
            if (Challenge == null) { _phase = Phase.Summary; return; }
            _asked++;
            _answer = "";
            _timeLeft = Challenge.TimeLimitSeconds;
            _phase = Phase.Asking;
            _focusField = true;
        }

        void Submit(string answer)
        {
            if (_phase != Phase.Asking) return;
            var subject = Challenge.Subject;
            bool correct = Challenge.Check(answer);

            if (!correct && Challenge.ShieldCharges > 0 && _timeLeft > 0f)
            {
                Challenge.ShieldCharges--;
                MessageFeed.Post("Grammar Shield blocked that mistake. Try again!", MessageFeed.Hint);
                _answer = "";
                return;
            }

            VocabularyService.Journal.RecordChallenge(subject.Word, correct);
            _lastWasCorrect = correct;
            if (correct)
            {
                _correct++;
                _feedback = $"Correct! {subject.Word}: {subject.Definition}";
            }
            else
            {
                string right = string.Join(" / ", Challenge.Answers);
                _feedback = (_timeLeft <= 0f ? "Time's up! " : "Not quite. ") +
                            $"The answer was \"{right}\".\n{subject.Word}: {subject.Definition}";
            }
            _phase = Phase.Feedback;
        }

        void Update()
        {
            if (_phase == Phase.Asking)
            {
                _timeLeft -= Time.unscaledDeltaTime;
                if (_timeLeft <= 0f) Submit("");
            }
        }

        void Finish()
        {
            VocabularyService.SaveJournal();
            Current = null;
            Time.timeScale = 1f;
            _onFinished?.Invoke(_correct);
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (Current == this)
            {
                Current = null;
                Time.timeScale = 1f;
            }
        }

        void OnGUI()
        {
            GUI.depth = -10;
            float w = HudStyle.Begin();
            var box = new Rect(w / 2f - 380f, 180f, 760f, 520f);
            GUI.Box(box, "");
            GUI.Box(box, "");
            GUILayout.BeginArea(new Rect(box.x + 30f, box.y + 20f, box.width - 60f, box.height - 40f));

            GUILayout.Label($"{_title}   ·   Question {_asked} of {_total}   ·   Correct: {_correct}", HudStyle.Small);
            GUILayout.Space(10f);

            switch (_phase)
            {
                case Phase.Asking: DrawQuestion(); break;
                case Phase.Feedback: DrawFeedback(); break;
                case Phase.Summary: DrawSummary(); break;
            }
            GUILayout.EndArea();
        }

        void DrawQuestion()
        {
            GUILayout.Label(Challenge.Prompt, HudStyle.Large);
            GUILayout.Space(8f);
            if (Challenge.Pattern != null)
                GUILayout.Label(Challenge.PatternText, HudStyle.Pattern);
            GUILayout.Space(8f);

            if (Challenge.IsMultipleChoice)
            {
                for (int i = 0; i < Challenge.Options.Count; i++)
                {
                    if (GUILayout.Button($"{i + 1}.  {Challenge.Options[i]}", HudStyle.Button, GUILayout.Height(44f)))
                        Submit(Challenge.Options[i]);
                }
                var e = Event.current;
                if (e.type == EventType.KeyDown && e.keyCode >= KeyCode.Alpha1 && e.keyCode <= KeyCode.Alpha4)
                {
                    int idx = e.keyCode - KeyCode.Alpha1;
                    if (idx < Challenge.Options.Count) { Submit(Challenge.Options[idx]); e.Use(); }
                }
            }
            else
            {
                var e = Event.current;
                if (e.type == EventType.KeyDown && (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter))
                {
                    Submit(_answer);
                    e.Use();
                }
                GUI.SetNextControlName("ChallengeAnswer");
                _answer = GUILayout.TextField(_answer, 32, HudStyle.Input, GUILayout.Height(48f));
                if (_focusField) { GUI.FocusControl("ChallengeAnswer"); _focusField = false; }
                if (GUILayout.Button("Answer (Enter)", HudStyle.Button, GUILayout.Height(40f))) Submit(_answer);
            }

            GUILayout.Space(10f);
            GUILayout.Label($"Time: {Mathf.CeilToInt(_timeLeft)}s" +
                            (Challenge.ShieldCharges > 0 ? $"   ·   Grammar Shield x{Challenge.ShieldCharges}" : ""), HudStyle.Small);
            DrawItemButtons();
        }

        void DrawItemButtons()
        {
            var inv = _player != null ? _player.GetComponent<Inventory>() : null;
            if (inv == null) return;
            GUILayout.BeginHorizontal();
            foreach (var t in new[] { VocabItemType.Dictionary, VocabItemType.LetterCrystal, VocabItemType.Hourglass, VocabItemType.GrammarShield })
            {
                int n = inv.Count(t);
                if (n <= 0) continue;
                if (GUILayout.Button($"{VocabItemCatalog.Get(t).displayName} x{n}", HudStyle.Button, GUILayout.Height(34f)))
                {
                    inv.Use(t);
                    _focusField = true;
                }
            }
            GUILayout.EndHorizontal();
        }

        void DrawFeedback()
        {
            GUILayout.Label(_lastWasCorrect ? "★" : "✗", HudStyle.Large);
            GUILayout.Label(_feedback, HudStyle.Large);
            var s = Challenge.Subject;
            if (s.Synonyms.Count > 0) GUILayout.Label("Similar: " + string.Join(", ", s.Synonyms), HudStyle.Small);
            if (s.Antonyms.Count > 0) GUILayout.Label("Opposite: " + string.Join(", ", s.Antonyms), HudStyle.Small);
            GUILayout.Space(16f);
            var e = Event.current;
            bool enter = e.type == EventType.KeyDown && (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter);
            if (GUILayout.Button("Next (Enter)", HudStyle.Button, GUILayout.Height(44f)) || enter)
            {
                if (enter) e.Use();
                NextQuestion();
            }
        }

        void DrawSummary()
        {
            GUILayout.Label($"You answered {_correct} of {_total} correctly.", HudStyle.Large);
            GUILayout.Space(16f);
            var e = Event.current;
            bool enter = e.type == EventType.KeyDown && (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter);
            if (GUILayout.Button("Seal the contract (Enter)", HudStyle.Button, GUILayout.Height(44f)) || enter)
            {
                if (enter) e.Use();
                Finish();
            }
        }
    }
}
