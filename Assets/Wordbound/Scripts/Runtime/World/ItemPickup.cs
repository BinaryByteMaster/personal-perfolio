using UnityEngine;

namespace Wordbound
{
    public class ItemPickup : MonoBehaviour
    {
        public VocabItemType type;

        void Update()
        {
            transform.Rotate(0f, 90f * Time.deltaTime, 0f);
            var progress = PlayerProgress.Instance;
            if (progress == null) return;
            if (Vector3.Distance(transform.position, progress.transform.position + Vector3.up * 0.5f) < 1.3f)
            {
                var inv = progress.GetComponent<Inventory>();
                if (inv != null) inv.Add(type);
                Destroy(gameObject);
            }
        }
    }
}
