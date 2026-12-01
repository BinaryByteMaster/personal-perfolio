using UnityEngine;
using Wordbound.Core;

namespace Wordbound
{
    /// <summary>Turns a <see cref="SpellResult"/> into things happening in the world.</summary>
    public static class SpellEffects
    {
        public static void Execute(SpellResult spell, GameObject caster, Vector3 aimPoint)
        {
            var rules = VocabularyService.Rules;
            var color = Prim.ElementColor(spell.Element);
            var origin = caster.transform.position + Vector3.up * 1.0f;
            var flatAim = new Vector3(aimPoint.x, origin.y, aimPoint.z);
            var dir = flatAim - origin;
            if (dir.sqrMagnitude < 0.01f) dir = caster.transform.forward;
            dir.Normalize();

            switch (spell.Intent)
            {
                case SpellIntent.Attack:
                {
                    int count = Mathf.Max(1, spell.ProjectileCount);
                    for (int i = 0; i < count; i++)
                    {
                        float angle = count == 1 ? 0f : Mathf.Lerp(-10f, 10f, i / (float)(count - 1));
                        var d = Quaternion.Euler(0f, angle, 0f) * dir;
                        float size = Mathf.Lerp(0.35f, 0.9f, Mathf.InverseLerp(8f, 45f, spell.Power));
                        SpellProjectile.Launch(origin + d * 0.8f, d, Team.Player, spell.Power, spell.Element,
                            spell.SpeedMultiplier, spell.Piercing, spell.AreaRadius, size);
                    }
                    break;
                }

                case SpellIntent.Defend:
                {
                    var health = caster.GetComponent<Health>();
                    float amount = spell.Power * rules.shieldPerPower;
                    health.AddShield(amount, rules.shieldSeconds * spell.DurationMultiplier, color);
                    WorldLabels.Spawn(caster.transform.position + Vector3.up * 2.2f, $"shield {Mathf.RoundToInt(amount)}", color);
                    // Area defend words also protect a radius: they push back nearby enemies.
                    if (spell.AreaRadius > 0f) Knockback(caster.transform.position, spell.AreaRadius + 1f, 4f);
                    break;
                }

                case SpellIntent.Heal:
                {
                    var health = caster.GetComponent<Health>();
                    float amount = spell.Power * rules.healPerPower;
                    if (spell.DurationMultiplier > 1f)
                    {
                        // "lasting mend": heal over time, more in total.
                        caster.GetComponent<StatusEffects>()?.ApplyRegen(amount * 1.4f, 5f);
                    }
                    else
                    {
                        health.Heal(amount);
                    }
                    VfxPulse.Spawn(caster.transform.position, 1.5f + spell.AreaRadius, color);
                    break;
                }

                case SpellIntent.Hinder:
                {
                    float radius = 4f + spell.AreaRadius;
                    float slow = Mathf.Min(rules.hinderMaxSlow, spell.Power * rules.hinderSlowPerPower);
                    float seconds = rules.hinderSeconds * spell.DurationMultiplier;
                    int affected = 0;
                    foreach (var col in Physics.OverlapSphere(aimPoint, radius, ~0, QueryTriggerInteraction.Ignore))
                    {
                        var h = col.GetComponentInParent<Health>();
                        if (h == null || h.team != Team.Enemy) continue;
                        var s = h.GetComponent<StatusEffects>();
                        if (s == null) continue;
                        s.ApplySlow(slow, seconds);
                        s.ApplyExposed(0.2f, seconds);
                        if (spell.Power >= 25f) s.ApplyStun(0.6f);
                        affected++;
                    }
                    VfxPulse.Spawn(aimPoint, radius, color);
                    if (affected == 0) MessageFeed.Post("No enemies there to hinder. Aim with the mouse.", MessageFeed.Hint);
                    break;
                }

                case SpellIntent.Empower:
                {
                    var status = caster.GetComponent<StatusEffects>();
                    float mult = 1f + spell.Power * rules.empowerPerPower;
                    float seconds = rules.empowerSeconds * spell.DurationMultiplier;
                    status.ApplyEmpower(mult, seconds);
                    if (spell.Element == Element.Storm) status.ApplyHaste(1.3f, seconds);
                    WorldLabels.Spawn(caster.transform.position + Vector3.up * 2.2f, $"power x{mult:0.00}", color);
                    VfxPulse.Spawn(caster.transform.position, 1.2f, color);
                    break;
                }
            }
        }

        public static void DamageArea(Vector3 point, float radius, Team team, float damage, Element element)
        {
            foreach (var col in Physics.OverlapSphere(point, radius, ~0, QueryTriggerInteraction.Ignore))
            {
                var h = col.GetComponentInParent<Health>();
                if (h != null && Health.CanDamage(team, h.team))
                    h.TakeDamage(damage, element, col.transform.position);
            }
        }

        static void Knockback(Vector3 center, float radius, float distance)
        {
            foreach (var enemy in EnemyBrain.Active)
            {
                var offset = enemy.transform.position - center;
                offset.y = 0f;
                if (offset.magnitude > radius) continue;
                enemy.Push(offset.normalized * distance);
            }
        }
    }
}
