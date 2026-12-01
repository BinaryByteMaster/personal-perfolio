using UnityEngine;
using Wordbound.Core;

namespace Wordbound
{
    /// <summary>
    /// Pet hook. For now a pet follows the wizard and boosts spells of its element ("pet resonance").
    /// Future: pet skills triggered by word categories, raised at the hub Pet Station.
    /// </summary>
    public class PetCompanion : MonoBehaviour
    {
        public string petName = "Phoenix";
        public Element element = Element.Fire;
        public Transform owner;
        public Vector3 followOffset = new Vector3(-1.2f, 1.4f, -0.8f);

        void LateUpdate()
        {
            if (owner == null) return;
            var target = owner.position + owner.rotation * followOffset;
            target.y += Mathf.Sin(Time.time * 3f) * 0.15f;
            transform.position = Vector3.Lerp(transform.position, target, 1f - Mathf.Exp(-6f * Time.deltaTime));
        }
    }
}
