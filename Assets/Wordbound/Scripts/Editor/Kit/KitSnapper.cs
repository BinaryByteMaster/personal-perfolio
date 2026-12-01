using UnityEditor;
using UnityEngine;
using Wordbound.Kit;

namespace Wordbound.EditorTools
{
    /// <summary>
    /// Keeps kit pieces on the 2 m grid while you move them with the normal Move/Rotate tools:
    /// floor tiles and walls snap to cell centres, thin walls/torches/banners to cell edges, small props
    /// to the 1 m half-grid, and rotations snap to 90 degrees. Characters and "Free" pieces are left alone.
    /// Toggle with Wordbound > Scene Kit > Auto Snap (or the checkbox in the Kit Palette).
    /// </summary>
    [InitializeOnLoad]
    public static class KitSnapper
    {
        const string Pref = "Wordbound.Kit.AutoSnap";

        public static bool Enabled
        {
            get => EditorPrefs.GetBool(Pref, true);
            set => EditorPrefs.SetBool(Pref, value);
        }

        static KitSnapper()
        {
            SceneView.duringSceneGui += OnSceneGui;
        }

        static void OnSceneGui(SceneView view)
        {
            if (!Enabled || EditorApplication.isPlayingOrWillChangePlaymode) return;
            foreach (var t in Selection.transforms)
            {
                if (!t.hasChanged) continue;
                t.hasChanged = false;
                var piece = t.GetComponent<KitPiece>();
                if (piece != null) Snap(piece, recordUndo: true);
            }
        }

        public static void Snap(KitPiece piece, bool recordUndo)
        {
            if (piece.snap == KitSnap.Free) return;
            var t = piece.transform;
            var euler = t.eulerAngles;
            bool upright = Mathf.Abs(Mathf.DeltaAngle(euler.x, 0f)) < 0.5f && Mathf.Abs(Mathf.DeltaAngle(euler.z, 0f)) < 0.5f;
            float yaw = KitGrid.SnapYaw(euler.y);
            var pos = KitGrid.Snap(t.position, piece.snap, yaw);
            var rot = upright ? Quaternion.Euler(0f, yaw, 0f) : t.rotation;
            if ((pos - t.position).sqrMagnitude < 1e-8f && Quaternion.Angle(rot, t.rotation) < 0.01f) return;
            if (recordUndo) Undo.RecordObject(t, "Snap kit piece");
            t.SetPositionAndRotation(pos, rot);
            t.hasChanged = false;
        }

        [MenuItem("Wordbound/Scene Kit/Auto Snap", priority = 140)]
        static void Toggle() => Enabled = !Enabled;

        [MenuItem("Wordbound/Scene Kit/Auto Snap", true)]
        static bool ToggleValidate()
        {
            Menu.SetChecked("Wordbound/Scene Kit/Auto Snap", Enabled);
            return true;
        }

        [MenuItem("Wordbound/Scene Kit/Snap Selection to Grid", priority = 141)]
        static void SnapSelection()
        {
            foreach (var t in Selection.transforms)
            foreach (var p in t.GetComponentsInChildren<KitPiece>())
                Snap(p, recordUndo: true);
        }
    }
}
