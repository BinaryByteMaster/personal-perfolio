using UnityEngine;

namespace Wordbound.Kit
{
    /// <summary>Soft flame flicker for torches, braziers and candles.</summary>
    [RequireComponent(typeof(Light))]
    public class KitFlicker : MonoBehaviour
    {
        [Range(0f, 1f)] public float amount = 0.18f;
        public float speed = 6f;
        Light _light;
        float _base;
        float _seed;

        void Awake()
        {
            _light = GetComponent<Light>();
            _base = _light.intensity;
            _seed = UnityEngine.Random.value * 100f;
        }

        void Update()
        {
            float n = Mathf.PerlinNoise(_seed, Time.time * speed);
            _light.intensity = _base * (1f - amount + n * amount * 2f);
        }
    }
}
