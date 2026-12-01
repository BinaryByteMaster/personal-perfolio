using UnityEngine;

namespace Wordbound
{
    public class XpOrb : MonoBehaviour
    {
        public float amount = 5f;
        const float MagnetRange = 6f;
        const float CollectRange = 0.9f;

        void Update()
        {
            var progress = PlayerProgress.Instance;
            if (progress == null) return;
            var target = progress.transform.position + Vector3.up * 0.8f;
            float d = Vector3.Distance(transform.position, target);
            if (d < CollectRange)
            {
                progress.AddXp(amount);
                Destroy(gameObject);
                return;
            }
            if (d < MagnetRange)
                transform.position = Vector3.MoveTowards(transform.position, target, (12f - d) * Time.deltaTime);
            transform.Rotate(0f, 180f * Time.deltaTime, 0f);
        }
    }
}
