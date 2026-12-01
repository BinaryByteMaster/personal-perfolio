using System.Collections.Generic;
using UnityEngine;
using Wordbound.Core;

namespace Wordbound
{
    /// <summary>
    /// Simple chase-and-telegraph enemy. Before each attack it shouts an attack WORD ("IGNITE!") and
    /// winds up. Casting that word's antonym ("douse", "extinguish") during the wind-up is a Perfect
    /// Counter; a spell of a stronger element is a normal Counter. Slowing an enemy stretches its
    /// wind-up, which buys you time to type.
    /// </summary>
    [RequireComponent(typeof(Health), typeof(StatusEffects), typeof(CharacterController))]
    public class EnemyBrain : MonoBehaviour
    {
        public static readonly List<EnemyBrain> Active = new List<EnemyBrain>();

        public enum State { Idle, Chase, Windup, Recover, Stunned }

        [Header("Identity")]
        public string displayName = "Slime";
        public bool isBoss;

        [Header("Movement")]
        public float moveSpeed = 2.5f;
        public float aggroRange = 14f;

        [Header("Attack")]
        [Tooltip("Words this enemy shouts when it attacks. Each should have a castable antonym.")]
        public string[] attackWords = { "crush" };
        public float attackRange = 2.2f;
        public float windupSeconds = 1.6f;
        public float recoverSeconds = 1.0f;
        public float attackDamage = 10f;
        public bool ranged;
        public float rangedProjectileSpeed = 9f;

        [Header("Rewards")]
        public float xpReward = 10f;
        [Range(0f, 1f)] public float itemDropChance = 0.15f;

        public State CurrentState { get; private set; } = State.Idle;
        public WordEntry CurrentAttackWord { get; private set; }
        public string CurrentAttackWordText { get; private set; }
        public bool IsTelegraphing => CurrentState == State.Windup;
        public float WindupProgress => CurrentState == State.Windup ? Mathf.Clamp01(_stateTime / windupSeconds) : 0f;

        Health _health;
        StatusEffects _status;
        CharacterController _cc;
        Transform _player;
        float _stateTime;
        float _stunSeconds;
        Vector3 _push;
        float _verticalVelocity;

        void Awake()
        {
            _health = GetComponent<Health>();
            _status = GetComponent<StatusEffects>();
            _cc = GetComponent<CharacterController>();
            _health.Died += OnDied;
        }

        void OnEnable() => Active.Add(this);
        void OnDisable() => Active.Remove(this);

        void Start()
        {
            var player = FindPlayer();
            if (player != null) _player = player.transform;
        }

        static PlayerController FindPlayer() => FindFirstObjectByType<PlayerController>();

        void Update()
        {
            if (_health.IsDead || _player == null) return;
            float speedMult = _status.SpeedMultiplier;
            _stateTime += Time.deltaTime * speedMult;

            if (_status.IsStunned && CurrentState != State.Stunned) Enter(State.Stunned);

            Vector3 toPlayer = _player.position - transform.position;
            toPlayer.y = 0f;
            float dist = toPlayer.magnitude;
            Vector3 move = Vector3.zero;

            switch (CurrentState)
            {
                case State.Idle:
                    if (dist < aggroRange) Enter(State.Chase);
                    break;

                case State.Chase:
                    if (dist <= attackRange) BeginWindup();
                    else move = toPlayer.normalized * moveSpeed * speedMult;
                    break;

                case State.Windup:
                    if (_stateTime >= windupSeconds) PerformAttack(toPlayer, dist);
                    break;

                case State.Recover:
                    if (_stateTime >= recoverSeconds) Enter(State.Chase);
                    break;

                case State.Stunned:
                    if (!_status.IsStunned && _stateTime >= _stunSeconds) Enter(State.Chase);
                    break;
            }

            if (toPlayer.sqrMagnitude > 0.01f && CurrentState != State.Stunned)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toPlayer), 8f * Time.deltaTime);

            _push = Vector3.Lerp(_push, Vector3.zero, 6f * Time.deltaTime);
            _verticalVelocity = _cc.isGrounded ? -1f : _verticalVelocity - 20f * Time.deltaTime;
            var velocity = move + _push;
            velocity.y = _verticalVelocity;
            _cc.Move(velocity * Time.deltaTime);
        }

        void Enter(State s)
        {
            CurrentState = s;
            _stateTime = 0f;
            if (s != State.Windup)
            {
                CurrentAttackWord = null;
                CurrentAttackWordText = null;
            }
        }

        void BeginWindup()
        {
            Enter(State.Windup);
            string word = attackWords.Length > 0 ? attackWords[Random.Range(0, attackWords.Length)] : "strike";
            CurrentAttackWordText = word;
            CurrentAttackWord = VocabularyService.Database.Get(word);

            // Antonym Mirror reflects the word automatically and teaches its opposite.
            var buffs = _player.GetComponent<PlayerBuffs>();
            if (buffs != null && buffs.mirrorCharges > 0 && CurrentAttackWord != null)
            {
                buffs.mirrorCharges--;
                var opposites = VocabularyService.Database.CastableAntonymsOf(word);
                string hint = opposites.Count > 0 ? string.Join(", ", opposites.ConvertAll(e => e.Word)) : "?";
                MessageFeed.Post($"Antonym Mirror reflects '{word}'! Its opposites: {hint}", MessageFeed.Learn, 7f);
                ApplyCounter(CounterKind.Antonym, 15f);
            }
        }

        void PerformAttack(Vector3 toPlayer, float dist)
        {
            var element = CurrentAttackWord != null ? CurrentAttackWord.Element : Element.Arcane;
            if (ranged)
            {
                SpellProjectile.Launch(transform.position + Vector3.up + toPlayer.normalized, toPlayer, Team.Enemy,
                    attackDamage, element, rangedProjectileSpeed / 16f, size: 0.5f);
            }
            else if (dist <= attackRange + 0.8f)
            {
                var health = _player.GetComponent<Health>();
                health?.TakeDamage(attackDamage, element, _player.position);
            }
            VfxPulse.Spawn(transform.position + toPlayer.normalized * Mathf.Min(dist, attackRange), 1.2f, Prim.ElementColor(element));
            Enter(State.Recover);
        }

        /// <summary>Called by <see cref="WordCaster"/> when a cast word counters this enemy's attack word.</summary>
        public void Counter(CounterKind kind, SpellResult spell)
        {
            ApplyCounter(kind, spell.Power);
        }

        void ApplyCounter(CounterKind kind, float power)
        {
            if (kind == CounterKind.None) return;
            var rules = VocabularyService.Rules;
            if (kind == CounterKind.Antonym)
            {
                _health.TakeDamage(power * rules.antonymCounterDamageMultiplier, Element.Arcane);
                Stun(rules.antonymCounterStunSeconds);
                WorldLabels.Spawn(transform.position + Vector3.up * 2.8f, "PERFECT COUNTER!", MessageFeed.Learn);
            }
            else
            {
                Stun(rules.elementCounterStunSeconds);
                WorldLabels.Spawn(transform.position + Vector3.up * 2.8f, "COUNTERED", MessageFeed.Good);
            }
        }

        public void Stun(float seconds)
        {
            _status.ApplyStun(seconds);
            _stunSeconds = seconds;
            Enter(State.Stunned);
        }

        public void Push(Vector3 impulse) => _push += impulse * 3f;

        void OnDied()
        {
            Loot.DropXp(transform.position, xpReward);
            if (Random.value < itemDropChance) Loot.DropRandomItem(transform.position);
            if (isBoss) MessageFeed.Post($"{displayName} is defeated!", MessageFeed.Good, 8f);
            Destroy(gameObject);
        }
    }
}
