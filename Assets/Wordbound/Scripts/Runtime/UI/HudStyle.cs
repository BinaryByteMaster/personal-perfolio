using UnityEngine;

namespace Wordbound
{
    /// <summary>Shared IMGUI styles and resolution scaling for the placeholder UI (1080p virtual canvas).</summary>
    public static class HudStyle
    {
        public const float VirtualHeight = 1080f;

        static bool _built;
        public static GUIStyle Small, Normal, Large, Pattern, Input, Button, Prompt, Centered, Shadowed;

        /// <summary>Scales the GUI to a 1080-tall virtual canvas. Returns the virtual width.</summary>
        public static float Begin()
        {
            Build();
            float scale = Screen.height / VirtualHeight;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));
            return Screen.width / scale;
        }

        public static float Scale => Screen.height / VirtualHeight;

        static void Build()
        {
            if (_built) return;
            _built = true;
            Small = new GUIStyle(GUI.skin.label) { fontSize = 18, wordWrap = true, richText = true };
            Normal = new GUIStyle(GUI.skin.label) { fontSize = 22, wordWrap = true, richText = true };
            Large = new GUIStyle(GUI.skin.label) { fontSize = 28, wordWrap = true, richText = true };
            Pattern = new GUIStyle(GUI.skin.label) { fontSize = 40, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            Input = new GUIStyle(GUI.skin.textField) { fontSize = 30, alignment = TextAnchor.MiddleLeft };
            Button = new GUIStyle(GUI.skin.button) { fontSize = 22 };
            Prompt = new GUIStyle(GUI.skin.label) { fontSize = 44, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, richText = true };
            Centered = new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.MiddleCenter, wordWrap = true, richText = true };
            Shadowed = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, richText = true };
        }

        static Texture2D _white;
        public static Texture2D White
        {
            get
            {
                if (_white == null)
                {
                    _white = new Texture2D(1, 1);
                    _white.SetPixel(0, 0, Color.white);
                    _white.Apply();
                }
                return _white;
            }
        }

        public static void Fill(Rect r, Color c)
        {
            var old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, White);
            GUI.color = old;
        }

        public static void Bar(Rect r, float fraction, Color fill, string label = null)
        {
            Fill(r, new Color(0f, 0f, 0f, 0.6f));
            Fill(new Rect(r.x + 2f, r.y + 2f, (r.width - 4f) * Mathf.Clamp01(fraction), r.height - 4f), fill);
            if (label != null) GUI.Label(r, label, Centered);
        }

        /// <summary>Label with a dark outline so it reads over any background.</summary>
        public static void OutlinedLabel(Rect r, string text, GUIStyle style, Color color)
        {
            var old = style.normal.textColor;
            style.normal.textColor = new Color(0f, 0f, 0f, 0.85f);
            for (int dx = -2; dx <= 2; dx += 2)
                for (int dy = -2; dy <= 2; dy += 2)
                    if (dx != 0 || dy != 0) GUI.Label(new Rect(r.x + dx, r.y + dy, r.width, r.height), text, style);
            style.normal.textColor = color;
            GUI.Label(r, text, style);
            style.normal.textColor = old;
        }
    }
}
