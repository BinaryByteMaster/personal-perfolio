using UnityEngine;
using UnityEngine.InputSystem;
using Wordbound.Core;

namespace Wordbound
{
    /// <summary>
    /// Placeholder HUD in IMGUI (no UI packages or prefabs needed). Shows bars, the spell prompt with
    /// a live preview of what your word will do, enemy attack words, the learning feed and items.
    /// Replace with UI Toolkit / uGUI when the real art arrives.
    /// </summary>
    public class WordboundHud : MonoBehaviour
    {
        public GameObject player;

        Health _health;
        Mana _mana;
        WordCaster _caster;
        PlayerProgress _progress;
        PlayerController _controller;
        Inventory _inventory;
        PlayerBuffs _buffs;
        bool _showHelp = true;

        void Start()
        {
            if (player == null)
            {
                var pc = FindFirstObjectByType<PlayerController>();
                if (pc != null) player = pc.gameObject;
            }
            if (player == null) return;
            _health = player.GetComponent<Health>();
            _mana = player.GetComponent<Mana>();
            _caster = player.GetComponent<WordCaster>();
            _progress = player.GetComponent<PlayerProgress>();
            _controller = player.GetComponent<PlayerController>();
            _inventory = player.GetComponent<Inventory>();
            _buffs = player.GetComponent<PlayerBuffs>();
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.f1Key.wasPressedThisFrame) _showHelp = !_showHelp;
        }

        void OnGUI()
        {
            if (player == null) return;
            float w = HudStyle.Begin();
            DrawWorldLabels();
            DrawEnemyWords();
            DrawBars();
            DrawFeed(w);
            DrawInventory();
            DrawPrompt(w);
            DrawInteractPrompt(w);
            if (_showHelp) DrawHelp(w);
            if (_health != null && _health.IsDead)
                HudStyle.OutlinedLabel(new Rect(0f, 400f, w, 80f), "You fell... (press Play again to restart)", HudStyle.Prompt, MessageFeed.Bad);
        }

        // ---- Top-left: health, mana, xp ----------------------------------------------------------
        void DrawBars()
        {
            float x = 24f, y = 20f;
            if (_health != null)
            {
                string shield = _health.Shield > 0.5f ? $"  (+{Mathf.RoundToInt(_health.Shield)} shield)" : "";
                HudStyle.Bar(new Rect(x, y, 360f, 30f), _health.Current / _health.maxHealth, new Color(0.9f, 0.25f, 0.35f),
                    $"HP {Mathf.CeilToInt(_health.Current)}/{_health.maxHealth:0}{shield}");
                y += 36f;
            }
            if (_mana != null)
            {
                HudStyle.Bar(new Rect(x, y, 360f, 26f), _mana.Current / _mana.maxMana, new Color(0.3f, 0.5f, 1f),
                    $"MP {Mathf.FloorToInt(_mana.Current)}/{_mana.maxMana:0}");
                y += 32f;
            }
            if (_progress != null)
            {
                HudStyle.Bar(new Rect(x, y, 360f, 18f), _progress.Xp / _progress.XpToNext, new Color(0.5f, 1f, 1f));
                y += 22f;
                var journal = VocabularyService.Journal;
                GUI.Label(new Rect(x, y, 600f, 30f),
                    $"Level {_progress.Level}   ·   Words known: {journal.DiscoveredCount}/{VocabularyService.Database.Count}", HudStyle.Small);
                y += 26f;
            }
            if (_buffs != null)
            {
                string b = _buffs.Describe();
                if (b.Length > 0) GUI.Label(new Rect(x, y, 900f, 30f), b, HudStyle.Small);
            }
        }

        // ---- Bottom-centre: the spell prompt -----------------------------------------------------
        void DrawPrompt(float w)
        {
            if (_caster == null || ChallengeSession.IsOpen) return;
            float y = HudStyle.VirtualHeight - 230f;

            if (!_caster.IsTyping)
            {
                string recast = string.IsNullOrEmpty(_caster.LastPhrase) ? "" : $"   ·   Right-click: recast \"{_caster.LastPhrase}\"";
                HudStyle.OutlinedLabel(new Rect(0f, y + 120f, w, 40f), "Press ENTER and type a word to cast it" + recast,
                    HudStyle.Shadowed, Color.white);
                return;
            }

            var panel = new Rect(w / 2f - 420f, y, 840f, 190f);
            HudStyle.Fill(panel, new Color(0.08f, 0.04f, 0.16f, 0.88f));
            HudStyle.Bar(new Rect(panel.x, panel.y, panel.width, 8f), _caster.TypingTimeLeft / _caster.TypingWindowTotal,
                new Color(0.75f, 0.45f, 1f));

            bool caretOn = Mathf.FloorToInt(Time.unscaledTime * 3f) % 2 == 0;
            string text = _caster.Buffer + (caretOn ? "|" : " ");
            HudStyle.OutlinedLabel(new Rect(panel.x, panel.y + 18f, panel.width, 70f), text, HudStyle.Prompt, Color.white);

            var p = _caster.Preview;
            string line;
            Color color;
            if (string.IsNullOrEmpty(_caster.Buffer))
            {
                line = "attack · shield · heal · hinder · empower  —  add \"fierce\", \"vast\", \"swift\", \"twin\"...";
                color = new Color(0.8f, 0.8f, 0.9f);
            }
            else if (p != null && p.Success)
            {
                color = Prim.ElementColor(p.Element);
                line = $"{p.DisplayPhrase}  —  {p.Element} {p.Intent}   ·   power {p.Power:0}   ·   mana {p.ManaCost:0}";
                if (p.SpellingCorrections.Count > 0) line += "   ·   (spelling?)";
                if (p.SynonymChain > 0) line += $"   ·   chain x{p.SynonymChain}";
                if (_mana != null && _mana.Current < p.ManaCost) { line += "   ·   NOT ENOUGH MANA"; color = MessageFeed.Bad; }
            }
            else
            {
                // Don't spoil: only say whether the word is magic yet.
                line = "...";
                color = new Color(0.6f, 0.6f, 0.7f);
            }
            HudStyle.OutlinedLabel(new Rect(panel.x + 10f, panel.y + 100f, panel.width - 20f, 40f), line, HudStyle.Shadowed, color);
            GUI.Label(new Rect(panel.x, panel.y + 145f, panel.width, 30f), "ENTER cast   ·   ESC cancel   ·   time is slowed while you type",
                HudStyle.Centered);
        }

        // ---- Right: learning feed ----------------------------------------------------------------
        void DrawFeed(float w)
        {
            float y = 20f;
            foreach (var e in MessageFeed.Entries)
            {
                var r = new Rect(w - 620f, y, 600f, 60f);
                float h = HudStyle.Small.CalcHeight(new GUIContent(e.Text), r.width - 16f) + 10f;
                r.height = h;
                HudStyle.Fill(r, new Color(0f, 0f, 0f, 0.55f));
                var old = HudStyle.Small.normal.textColor;
                HudStyle.Small.normal.textColor = e.Color;
                GUI.Label(new Rect(r.x + 8f, r.y + 4f, r.width - 16f, h), e.Text, HudStyle.Small);
                HudStyle.Small.normal.textColor = old;
                y += h + 6f;
            }
        }

        // ---- Bottom-left: items ------------------------------------------------------------------
        void DrawInventory()
        {
            if (_inventory == null) return;
            float x = 24f, y = HudStyle.VirtualHeight - 60f;
            for (int i = 0; i < _inventory.stacks.Count && i < 10; i++)
            {
                var s = _inventory.stacks[i];
                var info = VocabItemCatalog.Get(s.type);
                var r = new Rect(x, y - i * 30f - 0f, 330f, 28f);
                HudStyle.Fill(new Rect(r.x, r.y + 4f, 18f, 18f), info.color);
                GUI.Label(new Rect(r.x + 26f, r.y, r.width, r.height),
                    $"{(i + 1) % 10}  {info.displayName} x{s.count}{(info.passive ? " (auto)" : "")}", HudStyle.Small);
            }
        }

        // ---- World space: enemy attack words, floating numbers -----------------------------------
        void DrawEnemyWords()
        {
            var cam = Camera.main;
            if (cam == null) return;
            float scale = HudStyle.Scale;
            foreach (var enemy in EnemyBrain.Active)
            {
                var sp = cam.WorldToScreenPoint(enemy.transform.position + Vector3.up * (enemy.isBoss ? 4f : 2.4f));
                if (sp.z < 0f) continue;
                float x = sp.x / scale, y = (Screen.height - sp.y) / scale;

                var h = enemy.GetComponent<Health>();
                if (h != null)
                    HudStyle.Bar(new Rect(x - 50f, y + 34f, 100f, 10f), h.Current / h.maxHealth, new Color(0.9f, 0.3f, 0.3f));

                if (enemy.IsTelegraphing && enemy.CurrentAttackWordText != null)
                {
                    var el = enemy.CurrentAttackWord != null ? enemy.CurrentAttackWord.Element : Element.Arcane;
                    HudStyle.OutlinedLabel(new Rect(x - 200f, y - 10f, 400f, 40f), enemy.CurrentAttackWordText.ToUpperInvariant() + "!",
                        HudStyle.Shadowed, Prim.ElementColor(el));
                    HudStyle.Bar(new Rect(x - 60f, y + 26f, 120f, 6f), enemy.WindupProgress, Color.white);
                }
                else if (enemy.CurrentState == EnemyBrain.State.Stunned)
                {
                    HudStyle.OutlinedLabel(new Rect(x - 100f, y - 10f, 200f, 40f), "dazed", HudStyle.Shadowed, Color.gray);
                }
            }
        }

        void DrawWorldLabels()
        {
            var cam = Camera.main;
            if (cam == null) return;
            float scale = HudStyle.Scale;
            foreach (var l in WorldLabels.Labels)
            {
                float age = Time.realtimeSinceStartup - l.Born;
                var sp = cam.WorldToScreenPoint(l.Position + Vector3.up * age * 1.2f);
                if (sp.z < 0f) continue;
                var c = l.Color;
                c.a = 1f - age / WorldLabels.Lifetime;
                HudStyle.OutlinedLabel(new Rect(sp.x / scale - 150f, (Screen.height - sp.y) / scale - 20f, 300f, 40f), l.Text, HudStyle.Shadowed, c);
            }
        }

        void DrawInteractPrompt(float w)
        {
            if (_controller == null || _controller.NearbyInteractable == null || ChallengeSession.IsOpen) return;
            HudStyle.OutlinedLabel(new Rect(0f, HudStyle.VirtualHeight - 300f, w, 40f), _controller.NearbyInteractable.InteractPrompt,
                HudStyle.Shadowed, new Color(0.9f, 0.7f, 1f));
        }

        void DrawHelp(float w)
        {
            const string help =
                "<b>WORDBOUND prototype</b>  (F1 hides this)\n" +
                "WASD move · Mouse aim · Space dodge · E talk · 1-9 items\n" +
                "ENTER: type a word, ENTER again to cast it\n" +
                "Attack: blaze, frost, zap, douse, thorn...  Shield: shield, guard, barrier\n" +
                "Heal: heal, mend, soothe, restore   Hinder: slow, snare   Empower: focus, rally\n" +
                "Describing words: \"fierce blaze\", \"vast frost\", \"twin zap\", \"swift bolt\"\n" +
                "Harder words hit harder. Repeating a word weakens it; synonyms chain!\n" +
                "When an enemy shouts a word, cast its OPPOSITE to counter it.";
            var r = new Rect(24f, 230f, 640f, 230f);
            HudStyle.Fill(r, new Color(0f, 0f, 0f, 0.5f));
            GUI.Label(new Rect(r.x + 10f, r.y + 6f, r.width - 20f, r.height), help, HudStyle.Small);
        }
    }
}
