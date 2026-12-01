using UnityEngine;

namespace Wordbound.Kit
{
    /// <summary>
    /// A room written as text. Create one with Assets > Create > Wordbound > Room Layout, type the map,
    /// pick a theme and press "Build Room in Scene" in the inspector.
    /// </summary>
    [CreateAssetMenu(menuName = "Wordbound/Room Layout", fileName = "New Room Layout")]
    public class KitRoomLayout : ScriptableObject
    {
        public KitTheme theme = KitTheme.PurpleKeep;
        [TextArea(12, 40)]
        public string layout =
            "##T###B###T##\n" +
            "#...........#\n" +
            "#..w.....w..#\n" +
            "#....c.c....#\n" +
            "#.e.......e.#\n" +
            "#.....x.....#\n" +
            "#...........#\n" +
            "#.....@.....#\n" +
            "######D######";
        [Tooltip("Add a Kit Scene object so the room is playable (spawns the wizard at '@').")]
        public bool addKitScene = true;
        [Tooltip("Set ambient light, fog and camera colour from the theme.")]
        public bool applyThemeLighting = true;
    }
}
