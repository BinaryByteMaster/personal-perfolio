using UnityEngine;
using UnityEngine.InputSystem;

namespace Wordbound
{
    /// <summary>Something the player can press E on (Contract Demon, shop, pet station...).</summary>
    public interface IInteractable
    {
        string InteractPrompt { get; }
        void Interact(GameObject player);
    }

    /// <summary>
    /// Top-down movement, mouse aim, dodge roll, interact and item hotkeys.
    /// WASD move, mouse aims, Space dodges (i-frames), E interacts, 1-9 use items.
    /// Movement is locked while typing a word so letters never move the wizard.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public float moveSpeed = 6f;
        public float dodgeDistance = 5f;
        public float dodgeDuration = 0.22f;
        public float dodgeCooldown = 0.8f;
        public float interactRange = 2.8f;

        public Vector3 AimPoint { get; private set; }
        public IInteractable NearbyInteractable { get; private set; }
        public float DodgeReadyAt => _nextDodge;

        CharacterController _cc;
        WordCaster _caster;
        StatusEffects _status;
        Health _health;
        Inventory _inventory;
        float _dodgeUntil, _nextDodge;
        Vector3 _dodgeDir;
        float _verticalVelocity;

        void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _caster = GetComponent<WordCaster>();
            _status = GetComponent<StatusEffects>();
            _health = GetComponent<Health>();
            _inventory = GetComponent<Inventory>();
        }

        void Update()
        {
            if (_health != null && _health.IsDead) return;
            UpdateAim();
            FindInteractable();

            var kb = Keyboard.current;
            bool typing = (_caster != null && _caster.IsTyping) || ChallengeSession.IsOpen;
            Vector3 move = Vector3.zero;

            if (kb != null && !typing)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.z += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.z -= 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move.x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x += 1f;
                move = Vector3.ClampMagnitude(move, 1f);

                if (kb.spaceKey.wasPressedThisFrame && Time.time >= _nextDodge) StartDodge(move);
                if (kb.eKey.wasPressedThisFrame && NearbyInteractable != null) NearbyInteractable.Interact(gameObject);
                HandleItemKeys(kb);
            }

            float speed = moveSpeed * (_status != null ? _status.SpeedMultiplier : 1f);
            Vector3 velocity = move * speed;
            if (Time.time < _dodgeUntil) velocity = _dodgeDir * (dodgeDistance / dodgeDuration);

            _verticalVelocity = _cc.isGrounded ? -1f : _verticalVelocity - 20f * Time.deltaTime;
            velocity.y = _verticalVelocity;
            _cc.Move(velocity * Time.deltaTime);

            var look = AimPoint - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.05f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 20f * Time.unscaledDeltaTime);
        }

        void StartDodge(Vector3 move)
        {
            _dodgeDir = move.sqrMagnitude > 0.01f ? move.normalized : -transform.forward;
            _dodgeUntil = Time.time + dodgeDuration;
            _nextDodge = Time.time + dodgeCooldown;
            if (_health != null) _health.InvulnerableUntil = Time.time + dodgeDuration + 0.1f;
        }

        void UpdateAim()
        {
            var cam = Camera.main;
            if (cam == null || Mouse.current == null) return;
            var ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
            var plane = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));
            if (plane.Raycast(ray, out float enter)) AimPoint = ray.GetPoint(enter);
        }

        void FindInteractable()
        {
            NearbyInteractable = null;
            float best = interactRange;
            foreach (var col in Physics.OverlapSphere(transform.position, interactRange, ~0, QueryTriggerInteraction.Collide))
            {
                var i = col.GetComponentInParent<IInteractable>();
                if (i == null) continue;
                float d = Vector3.Distance(transform.position, col.transform.position);
                if (d <= best) { best = d; NearbyInteractable = i; }
            }
        }

        void HandleItemKeys(Keyboard kb)
        {
            if (_inventory == null) return;
            var keys = new[] { kb.digit1Key, kb.digit2Key, kb.digit3Key, kb.digit4Key, kb.digit5Key,
                               kb.digit6Key, kb.digit7Key, kb.digit8Key, kb.digit9Key, kb.digit0Key };
            for (int i = 0; i < keys.Length; i++)
                if (keys[i].wasPressedThisFrame) _inventory.UseSlot(i);
        }
    }
}
