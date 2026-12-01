using System.Collections.Generic;
using UnityEngine;

namespace Wordbound
{
    /// <summary>Side feed of learning moments and combat callouts, drawn by <see cref="WordboundHud"/>.</summary>
    public static class MessageFeed
    {
        public static readonly Color Info = new Color(0.92f, 0.92f, 1f);
        public static readonly Color Good = new Color(0.55f, 1f, 0.6f);
        public static readonly Color Learn = new Color(1f, 0.85f, 0.35f);
        public static readonly Color Hint = new Color(0.7f, 0.8f, 1f);
        public static readonly Color Bad = new Color(1f, 0.5f, 0.5f);

        public struct Entry
        {
            public string Text;
            public Color Color;
            public float ExpiresRealtime;
        }

        const int MaxEntries = 8;
        static readonly List<Entry> _entries = new List<Entry>();
        public static IReadOnlyList<Entry> Entries
        {
            get
            {
                _entries.RemoveAll(e => e.ExpiresRealtime < Time.realtimeSinceStartup);
                return _entries;
            }
        }

        public static void Post(string text, Color color, float seconds = 5f)
        {
            _entries.Add(new Entry { Text = text, Color = color, ExpiresRealtime = Time.realtimeSinceStartup + seconds });
            while (_entries.Count > MaxEntries) _entries.RemoveAt(0);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => _entries.Clear();
    }

    /// <summary>Floating numbers and words in the world ("24!", "COUNTERED!").</summary>
    public static class WorldLabels
    {
        public struct Label
        {
            public Vector3 Position;
            public string Text;
            public Color Color;
            public float Born;
        }

        public const float Lifetime = 1.1f;
        static readonly List<Label> _labels = new List<Label>();

        public static List<Label> Labels
        {
            get
            {
                _labels.RemoveAll(l => Time.realtimeSinceStartup - l.Born > Lifetime);
                return _labels;
            }
        }

        public static void Spawn(Vector3 position, string text, Color color)
        {
            position += new Vector3(Random.Range(-0.3f, 0.3f), 0f, Random.Range(-0.3f, 0.3f));
            _labels.Add(new Label { Position = position, Text = text, Color = color, Born = Time.realtimeSinceStartup });
            if (_labels.Count > 40) _labels.RemoveAt(0);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => _labels.Clear();
    }
}
