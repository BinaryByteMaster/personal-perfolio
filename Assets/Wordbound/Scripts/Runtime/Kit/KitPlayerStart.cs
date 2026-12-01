using UnityEngine;

namespace Wordbound.Kit
{
    /// <summary>Marks where the wizard spawns in a kit scene. Invisible in play mode.</summary>
    public class KitPlayerStart : MonoBehaviour
    {
        void Awake()
        {
            foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.85f, 0.3f, 0.8f);
            Gizmos.DrawWireCube(transform.position + Vector3.up, new Vector3(0.9f, 2f, 0.9f));
            Gizmos.DrawRay(transform.position + Vector3.up, transform.forward * 1.2f);
        }
    }
}
