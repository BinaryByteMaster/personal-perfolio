using UnityEngine;

namespace Wordbound
{
    /// <summary>Fixed-angle follow camera for the toy-dungeon look.</summary>
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 14f, -10f);
        public float smoothing = 8f;

        void LateUpdate()
        {
            if (target == null) return;
            var desired = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-smoothing * Time.unscaledDeltaTime));
            transform.rotation = Quaternion.LookRotation(target.position + Vector3.up * 0.5f - transform.position);
        }
    }
}
