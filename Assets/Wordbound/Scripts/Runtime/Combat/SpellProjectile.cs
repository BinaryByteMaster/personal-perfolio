using System.Collections.Generic;
using UnityEngine;
using Wordbound.Core;

namespace Wordbound
{
    /// <summary>
    /// A flying word-spell. Uses sphere casts instead of physics bodies so fast projectiles never
    /// tunnel through enemies, and so it works without any layer setup.
    /// </summary>
    public class SpellProjectile : MonoBehaviour
    {
        public float speed = 16f;
        public float radius = 0.35f;
        public float lifetime = 2.5f;

        Team _team;
        float _damage;
        Element _element;
        bool _piercing;
        float _areaRadius;
        Vector3 _dir;
        float _dieAt;
        readonly HashSet<Health> _alreadyHit = new HashSet<Health>();

        public static SpellProjectile Launch(Vector3 origin, Vector3 direction, Team team, float damage, Element element,
            float speedMultiplier = 1f, bool piercing = false, float areaRadius = 0f, float size = 0.45f)
        {
            var go = Prim.Make(PrimitiveType.Sphere, $"{element} Bolt", origin, Vector3.one * size,
                Prim.ElementColor(element), keepCollider: false);
            var p = go.AddComponent<SpellProjectile>();
            p._team = team;
            p._damage = damage;
            p._element = element;
            p._piercing = piercing;
            p._areaRadius = areaRadius;
            p._dir = direction.normalized;
            p.speed *= speedMultiplier;
            p.radius = size * 0.7f;
            p._dieAt = Time.time + p.lifetime;
            return p;
        }

        void Update()
        {
            float step = speed * Time.deltaTime;
            var hits = Physics.SphereCastAll(transform.position, radius, _dir, step, ~0, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (var hit in hits)
            {
                var health = hit.collider.GetComponentInParent<Health>();
                if (health == null)
                {
                    // Walls, cover and floor stop the spell. Ignore the floor when skimming over it.
                    if (hit.normal.y > 0.7f) continue;
                    Explode(hit.point);
                    return;
                }
                if (!Health.CanDamage(_team, health.team) || _alreadyHit.Contains(health)) continue;

                _alreadyHit.Add(health);
                if (_areaRadius > 0f)
                {
                    Explode(hit.point);
                    return;
                }
                health.TakeDamage(_damage, _element, hit.point);
                if (!_piercing)
                {
                    Destroy(gameObject);
                    return;
                }
            }

            transform.position += _dir * step;
            if (Time.time > _dieAt)
            {
                if (_areaRadius > 0f) Explode(transform.position);
                else Destroy(gameObject);
            }
        }

        void Explode(Vector3 point)
        {
            if (_areaRadius > 0f)
            {
                SpellEffects.DamageArea(point, _areaRadius, _team, _damage, _element);
                VfxPulse.Spawn(point, _areaRadius, Prim.ElementColor(_element));
            }
            Destroy(gameObject);
        }
    }
}
