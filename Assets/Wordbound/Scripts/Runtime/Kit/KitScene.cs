using UnityEngine;

namespace Wordbound.Kit
{
    /// <summary>
    /// Makes a room built from the kit playable: on Play it spawns the wizard at the Player Start
    /// (or at this object), sets up the follow camera and the HUD. Enemy, crate and fountain prefabs
    /// already carry their own gameplay, so nothing else is needed.
    /// </summary>
    public class KitScene : MonoBehaviour
    {
        [Tooltip("Model for the wizard. Leave empty for the placeholder capsule.")]
        public GameObject wizardLook;
        [Tooltip("Model for the pet companion. Leave empty for the placeholder sphere.")]
        public GameObject petLook;
        public bool starterItems = true;
        public bool spawnPet = true;
        public Color cameraBackground = new Color(0.12f, 0.08f, 0.2f);
        [TextArea] public string welcomeMessage = "Press ENTER, type a word like \"blaze\", then ENTER again.";

        void Awake()
        {
            VocabularyService.Engine.History.Clear();

            var start = FindFirstObjectByType<KitPlayerStart>();
            var feet = start != null ? start.transform.position : transform.position;
            float yaw = start != null ? start.transform.eulerAngles.y : 0f;

            var player = WordboundRig.BuildPlayer(feet + Vector3.up, starterItems, spawnPet, wizardLook, petLook, yaw);
            WordboundRig.BuildCamera(player.transform, cameraBackground);
            WordboundRig.BuildLight();

            var hud = new GameObject("HUD").AddComponent<WordboundHud>();
            hud.player = player;
            if (!string.IsNullOrEmpty(welcomeMessage)) MessageFeed.Post(welcomeMessage, MessageFeed.Learn, 10f);
        }
    }
}
