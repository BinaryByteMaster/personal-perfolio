using UnityEngine;

namespace Wordbound
{
    /// <summary>Timed buffs and debuffs from Hinder and Empower words.</summary>
    public class StatusEffects : MonoBehaviour
    {
        float _slow, _slowUntil;
        float _stunUntil;
        float _exposed, _exposedUntil;
        float _empower = 1f, _empowerUntil;
        float _haste = 1f, _hasteUntil;
        float _regenPerSecond, _regenUntil;
        Health _health;

        void Awake() => _health = GetComponent<Health>();

        public bool IsStunned => Time.time < _stunUntil;
        public bool IsSlowed => Time.time < _slowUntil;
        public bool IsEmpowered => Time.time < _empowerUntil;

        /// <summary>Movement and wind-up speed. Slowed enemies give you more time to type a counter.</summary>
        public float SpeedMultiplier
        {
            get
            {
                float m = 1f;
                if (Time.time < _slowUntil) m *= 1f - _slow;
                if (Time.time < _hasteUntil) m *= _haste;
                return m;
            }
        }

        public float DamageTakenMultiplier => Time.time < _exposedUntil ? 1f + _exposed : 1f;
        public float SpellPowerMultiplier => Time.time < _empowerUntil ? _empower : 1f;

        public void ApplySlow(float amount, float seconds)
        {
            _slow = Mathf.Clamp01(Mathf.Max(IsSlowed ? _slow : 0f, amount));
            _slowUntil = Mathf.Max(_slowUntil, Time.time + seconds);
        }

        public void ApplyStun(float seconds) => _stunUntil = Mathf.Max(_stunUntil, Time.time + seconds);

        public void ApplyExposed(float extraDamage, float seconds)
        {
            _exposed = Mathf.Max(Time.time < _exposedUntil ? _exposed : 0f, extraDamage);
            _exposedUntil = Mathf.Max(_exposedUntil, Time.time + seconds);
        }

        public void ApplyEmpower(float multiplier, float seconds)
        {
            _empower = Mathf.Max(IsEmpowered ? _empower : 1f, multiplier);
            _empowerUntil = Mathf.Max(_empowerUntil, Time.time + seconds);
        }

        public void ApplyHaste(float multiplier, float seconds)
        {
            _haste = Mathf.Max(Time.time < _hasteUntil ? _haste : 1f, multiplier);
            _hasteUntil = Mathf.Max(_hasteUntil, Time.time + seconds);
        }

        public void ApplyRegen(float totalAmount, float seconds)
        {
            _regenPerSecond = totalAmount / Mathf.Max(0.1f, seconds);
            _regenUntil = Time.time + seconds;
        }

        void Update()
        {
            if (_health != null && Time.time < _regenUntil)
                _health.Heal(_regenPerSecond * Time.deltaTime);
        }
    }
}
