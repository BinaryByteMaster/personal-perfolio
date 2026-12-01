using UnityEngine;

namespace Wordbound.Kit
{
    /// <summary>Gives a light the colour of a palette slot (torch flame, crystal, fountain water).</summary>
    [RequireComponent(typeof(Light))]
    public class KitLightTint : MonoBehaviour
    {
        public KitSlot slot = KitSlot.Glow;
        [Range(0f, 1f)] public float whiten = 0.2f;

        public void Apply(KitPalette palette)
        {
            if (palette == null) return;
            GetComponent<Light>().color = Color.Lerp(palette[slot], Color.white, whiten);
        }
    }
}
