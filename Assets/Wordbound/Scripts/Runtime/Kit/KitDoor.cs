using UnityEngine;

namespace Wordbound.Kit
{
    /// <summary>Door that swings open when the wizard comes close and closes again behind them.</summary>
    public class KitDoor : MonoBehaviour
    {
        public Transform hinge;
        public float openAngle = 100f;
        public float openDistance = 2.6f;
        public float speed = 6f;
        [Tooltip("Locked doors stay shut (open them from a script, e.g. after a vocabulary challenge).")]
        public bool locked;

        float _angle;

        public bool IsOpen => _angle > openAngle * 0.5f;

        void Update()
        {
            if (hinge == null) return;
            var player = PlayerProgress.Instance;
            bool wantOpen = !locked && player != null &&
                            Vector3.Distance(player.transform.position, transform.position) < openDistance;
            float target = wantOpen ? openAngle : 0f;
            _angle = Mathf.Lerp(_angle, target, 1f - Mathf.Exp(-speed * Time.deltaTime));
            hinge.localRotation = Quaternion.Euler(0f, -_angle, 0f);
        }
    }
}
