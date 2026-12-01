using UnityEngine;

namespace Wordbound
{
    /// <summary>Placeholder effect: a flat disc that grows then disappears.</summary>
    public class VfxPulse : MonoBehaviour
    {
        float _radius, _age;
        const float Duration = 0.35f;

        public static void Spawn(Vector3 position, float radius, Color color)
        {
            var go = Prim.Make(PrimitiveType.Cylinder, "Pulse", new Vector3(position.x, 0.05f, position.z),
                new Vector3(0.1f, 0.02f, 0.1f), color, keepCollider: false);
            go.AddComponent<VfxPulse>()._radius = radius;
        }

        void Update()
        {
            _age += Time.unscaledDeltaTime;
            float d = Mathf.Lerp(0.1f, _radius * 2f, _age / Duration);
            transform.localScale = new Vector3(d, 0.02f, d);
            if (_age >= Duration) Destroy(gameObject);
        }
    }
}
