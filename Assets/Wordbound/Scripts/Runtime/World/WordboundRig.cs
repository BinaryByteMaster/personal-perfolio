using UnityEngine;
using Wordbound.Core;

namespace Wordbound
{
    /// <summary>
    /// Builds the playable wizard (movement, word casting, health, mana, inventory, pet), the follow
    /// camera and a fallback light. Shared by the greybox PrototypeBootstrap and by kit scenes (KitScene).
    /// </summary>
    public static class WordboundRig
    {
        /// <param name="at">Centre of the wizard's body (feet are 1 m lower).</param>
        /// <param name="look">Optional model shown instead of the placeholder capsule (pivot at the feet).</param>
        /// <param name="petLook">Optional model for the pet (pivot at the feet).</param>
        public static GameObject BuildPlayer(Vector3 at, bool starterItems = true, bool spawnPet = true,
            GameObject look = null, GameObject petLook = null, float yaw = 0f)
        {
            GameObject p;
            if (look != null)
            {
                p = new GameObject("Wizard");
                p.transform.position = at;
                var model = Object.Instantiate(look, p.transform);
                model.name = "Look";
                model.transform.localPosition = new Vector3(0f, -1f, 0f);
                model.transform.localRotation = Quaternion.identity;
                foreach (var c in model.GetComponentsInChildren<Collider>()) Object.Destroy(c);
            }
            else
            {
                p = Prim.Make(PrimitiveType.Capsule, "Wizard", at, Vector3.one, new Color(0.65f, 0.35f, 0.95f));
                Object.Destroy(p.GetComponent<Collider>()); // CharacterController is the collider
                var hat = Prim.Make(PrimitiveType.Cylinder, "Hat", at + Vector3.up * 1.15f, new Vector3(0.9f, 0.15f, 0.9f),
                    new Color(0.45f, 0.2f, 0.75f), p.transform, keepCollider: false);
                hat.transform.localPosition = new Vector3(0f, 1.05f, 0f);
                var staff = Prim.Make(PrimitiveType.Cube, "Staff Tip", at, new Vector3(0.2f, 0.2f, 0.2f),
                    new Color(0.85f, 0.5f, 1f), p.transform, keepCollider: false);
                staff.transform.localPosition = new Vector3(0.45f, 0.4f, 0.4f);
            }
            p.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            var cc = p.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.45f;
            var health = p.AddComponent<Health>();
            health.team = Team.Player;
            health.SetMaxHealth(100f, refill: true);
            p.AddComponent<Mana>();
            p.AddComponent<StatusEffects>();
            p.AddComponent<PlayerBuffs>();
            p.AddComponent<PlayerProgress>();
            var inventory = p.AddComponent<Inventory>();
            p.AddComponent<PlayerController>();
            var caster = p.AddComponent<WordCaster>();

            if (starterItems)
                foreach (VocabItemType t in System.Enum.GetValues(typeof(VocabItemType)))
                    inventory.Add(t, 1, announce: false);

            if (spawnPet)
            {
                GameObject pet;
                var petPos = at + new Vector3(-1f, 0.4f, -1f);
                if (petLook != null)
                {
                    pet = new GameObject("Pet");
                    pet.transform.position = petPos;
                    var model = Object.Instantiate(petLook, pet.transform);
                    model.name = "Look";
                    model.transform.localPosition = new Vector3(0f, -0.4f, 0f);
                    foreach (var c in model.GetComponentsInChildren<Collider>()) Object.Destroy(c);
                }
                else
                {
                    pet = Prim.Make(PrimitiveType.Sphere, "Pet: Phoenix", at + new Vector3(-1f, 1.4f, -1f),
                        Vector3.one * 0.5f, Prim.ElementColor(Element.Fire), keepCollider: false);
                }
                var comp = pet.AddComponent<PetCompanion>();
                comp.owner = p.transform;
                comp.element = Element.Fire;
                if (petLook != null) comp.followOffset = new Vector3(-1.2f, 0.6f, -0.8f);
                caster.companion = comp;
            }

            health.Died += () => MessageFeed.Post("You fell! Stop and press Play to try again.", MessageFeed.Bad, 30f);
            return p;
        }

        public static Camera BuildCamera(Transform target, Color? background = null)
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = background ?? new Color(0.12f, 0.08f, 0.2f);
            cam.fieldOfView = 50f;
            var follow = cam.gameObject.GetComponent<CameraFollow>();
            if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
            follow.target = target;
            cam.transform.position = target.position + follow.offset;
            return cam;
        }

        public static void BuildLight()
        {
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type == LightType.Directional) return;
            var go = new GameObject("Sun");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }
    }
}
