using UnityEngine;
using Wordbound.Core;

namespace Wordbound
{
    /// <summary>Placeholder art: coloured Unity primitives until the low-poly models arrive.</summary>
    public static class Prim
    {
        public static GameObject Make(PrimitiveType type, string name, Vector3 position, Vector3 scale, Color color,
            Transform parent = null, bool keepCollider = true)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.localScale = scale;
            Tint(go, color);
            if (!keepCollider)
            {
                var col = go.GetComponent<Collider>();
                if (col != null) Object.Destroy(col);
            }
            return go;
        }

        public static void Tint(GameObject go, Color color)
        {
            var r = go.GetComponent<Renderer>();
            if (r != null) r.material.color = color; // works for Built-in Standard and URP Lit ([MainColor])
        }

        public static Color ElementColor(Element e)
        {
            switch (e)
            {
                case Element.Fire: return new Color(1f, 0.45f, 0.1f);
                case Element.Ice: return new Color(0.65f, 0.92f, 1f);
                case Element.Water: return new Color(0.2f, 0.5f, 1f);
                case Element.Storm: return new Color(1f, 0.93f, 0.3f);
                case Element.Earth: return new Color(0.6f, 0.42f, 0.22f);
                case Element.Nature: return new Color(0.3f, 0.85f, 0.3f);
                case Element.Light: return new Color(1f, 1f, 0.78f);
                case Element.Shadow: return new Color(0.4f, 0.18f, 0.55f);
                default: return new Color(0.75f, 0.45f, 1f); // Arcane
            }
        }

        public static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);
    }
}
