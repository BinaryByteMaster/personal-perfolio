using System;
using UnityEngine;

namespace Wordbound.Kit
{
    /// <summary>
    /// On every kit prefab. Remembers which recipe built it, its theme and the paint slot of each
    /// sub-mesh, so the editor can snap it to the grid and re-theme it.
    /// </summary>
    [DisallowMultipleComponent]
    public class KitPiece : MonoBehaviour
    {
        public string pieceId;
        public KitTheme theme;
        public KitSnap snap = KitSnap.Cell;
        [Tooltip("Paint slot of each material on the child Mesh renderer, in order.")]
        public KitSlot[] slots = Array.Empty<KitSlot>();

        public KitPieceDef Definition => KitCatalog.Get(pieceId);
        public bool Themed => Definition != null && Definition.themed;

        public MeshRenderer MeshRenderer
        {
            get
            {
                var t = transform.Find("Mesh");
                if (t == null) t = transform.Find("Hinge/Mesh");
                return t != null ? t.GetComponent<MeshRenderer>() : GetComponentInChildren<MeshRenderer>(true);
            }
        }

        /// <summary>The palette this piece is painted with right now.</summary>
        public KitPalette CurrentPalette
        {
            get
            {
                var def = Definition;
                if (def == null) return KitThemes.Palette(theme);
                return def.themed ? KitThemes.Palette(theme) : def.palette;
            }
        }

        /// <summary>
        /// Re-paints the piece for a theme. <paramref name="materialFor"/> supplies the material for a slot
        /// (the editor passes the generated material assets). Unthemed pieces (crates, creatures) only
        /// update their light colours.
        /// </summary>
        public void ApplyTheme(KitTheme newTheme, Func<KitTheme, KitSlot, Material> materialFor)
        {
            theme = newTheme;
            var def = Definition;
            if (def != null && def.themed && materialFor != null)
            {
                var r = MeshRenderer;
                if (r != null)
                {
                    var mats = new Material[slots.Length];
                    for (int i = 0; i < slots.Length; i++) mats[i] = materialFor(newTheme, slots[i]);
                    r.sharedMaterials = mats;
                }
            }
            var palette = CurrentPalette;
            foreach (var tint in GetComponentsInChildren<KitLightTint>(true)) tint.Apply(palette);
        }
    }
}
