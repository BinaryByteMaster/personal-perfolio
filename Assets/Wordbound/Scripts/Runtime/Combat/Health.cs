using System;
using UnityEngine;
using Wordbound.Core;

namespace Wordbound
{
    public enum Team { Player, Enemy, Neutral }

    /// <summary>Hit points, elemental nature and word shields for anything that can be hurt.</summary>
    public class Health : MonoBehaviour
    {
        public Team team = Team.Enemy;
        public float maxHealth = 50f;
        [Tooltip("The creature's own element. Attacks it is weak to deal more damage.")]
        public Element element = Element.Arcane;

        public float Current { get; private set; }
        public float Shield { get; private set; }
        public bool IsDead { get; private set; }
        public float InvulnerableUntil { get; set; }

        public event Action<float, Element> Damaged;
        public event Action Died;
        /// <summary>Return true to cancel death (Phoenix Feather). Called once per lethal hit.</summary>
        public Func<bool> TryPreventDeath;

        float _shieldUntil;
        GameObject _shieldVisual;
        StatusEffects _status;

        void Awake()
        {
            Current = maxHealth;
            _status = GetComponent<StatusEffects>();
        }

        public static bool CanDamage(Team attacker, Team target)
        {
            if (attacker == Team.Player) return target != Team.Player;
            if (attacker == Team.Enemy) return target == Team.Player;
            return false;
        }

        /// <summary>Applies elemental multipliers, shields and status effects. Returns damage dealt to health.</summary>
        public float TakeDamage(float amount, Element attackElement, Vector3? hitPoint = null)
        {
            if (IsDead || amount <= 0f) return 0f;
            if (Time.time < InvulnerableUntil)
            {
                WorldLabels.Spawn(transform.position + Vector3.up * 2f, "dodge", Color.white);
                return 0f;
            }

            float mult = ElementChart.DamageMultiplier(attackElement, element, VocabularyService.Rules);
            if (_status != null) mult *= _status.DamageTakenMultiplier;
            float dmg = amount * mult;

            if (Shield > 0f)
            {
                float absorbed = Mathf.Min(Shield, dmg);
                Shield -= absorbed;
                dmg -= absorbed;
                if (Shield <= 0f) ClearShield();
            }

            Current = Mathf.Max(0f, Current - dmg);
            var color = mult > 1.01f ? new Color(1f, 0.85f, 0.2f) : mult < 0.99f ? new Color(0.7f, 0.7f, 0.7f) : Color.white;
            string label = Mathf.RoundToInt(dmg).ToString() + (mult > 1.01f ? "!" : "");
            WorldLabels.Spawn((hitPoint ?? transform.position) + Vector3.up * 1.5f, label, color);
            Damaged?.Invoke(dmg, attackElement);

            if (Current <= 0f)
            {
                if (TryPreventDeath != null && TryPreventDeath())
                {
                    Current = maxHealth * 0.5f;
                    return dmg;
                }
                IsDead = true;
                Died?.Invoke();
            }
            return dmg;
        }

        public float Heal(float amount)
        {
            if (IsDead) return 0f;
            float before = Current;
            Current = Mathf.Min(maxHealth, Current + amount);
            float healed = Current - before;
            if (healed > 0.5f)
                WorldLabels.Spawn(transform.position + Vector3.up * 2f, "+" + Mathf.RoundToInt(healed), new Color(0.4f, 1f, 0.5f));
            return healed;
        }

        public void SetMaxHealth(float value, bool refill)
        {
            maxHealth = value;
            Current = refill ? maxHealth : Mathf.Min(Current, maxHealth);
        }

        public void AddShield(float amount, float seconds, Color color)
        {
            Shield = Mathf.Max(Shield, amount);
            _shieldUntil = Time.time + seconds;
            if (_shieldVisual == null)
            {
                _shieldVisual = Prim.Make(PrimitiveType.Cylinder, "Word Shield", transform.position,
                    new Vector3(2.6f, 0.03f, 2.6f), color, transform, keepCollider: false);
                _shieldVisual.transform.localPosition = new Vector3(0f, -0.95f, 0f);
            }
            Prim.Tint(_shieldVisual, color);
        }

        void ClearShield()
        {
            Shield = 0f;
            if (_shieldVisual != null) Destroy(_shieldVisual);
        }

        void Update()
        {
            if (Shield > 0f && Time.time > _shieldUntil) ClearShield();
        }
    }
}
