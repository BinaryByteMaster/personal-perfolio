using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wordbound
{
    /// <summary>Stacks of vocabulary items. Slots follow pickup order; keys 1-9, 0 use them.</summary>
    public class Inventory : MonoBehaviour
    {
        [Serializable]
        public class Stack
        {
            public VocabItemType type;
            public int count;
        }

        public List<Stack> stacks = new List<Stack>();

        void Awake()
        {
            var health = GetComponent<Health>();
            if (health != null) health.TryPreventDeath = UsePhoenixFeather;
        }

        public int Count(VocabItemType type)
        {
            foreach (var s in stacks) if (s.type == type) return s.count;
            return 0;
        }

        public void Add(VocabItemType type, int amount = 1, bool announce = true)
        {
            var stack = stacks.Find(s => s.type == type);
            if (stack == null) stacks.Add(stack = new Stack { type = type });
            stack.count += amount;
            if (announce)
            {
                var info = VocabItemCatalog.Get(type);
                MessageFeed.Post($"Found {info.displayName}: {info.description}", info.color);
            }
        }

        public bool Remove(VocabItemType type)
        {
            var stack = stacks.Find(s => s.type == type);
            if (stack == null || stack.count <= 0) return false;
            stack.count--;
            if (stack.count == 0) stacks.Remove(stack);
            return true;
        }

        public void UseSlot(int index)
        {
            if (index < 0 || index >= stacks.Count) return;
            Use(stacks[index].type);
        }

        public bool Use(VocabItemType type)
        {
            if (Count(type) <= 0) return false;
            if (VocabItemEffects.Use(type, gameObject))
            {
                Remove(type);
                return true;
            }
            return false;
        }

        bool UsePhoenixFeather()
        {
            if (!Remove(VocabItemType.PhoenixFeather)) return false;
            MessageFeed.Post("The Phoenix Feather burns bright. You rise again!", MessageFeed.Good, 6f);
            VfxPulse.Spawn(transform.position, 3f, new Color(1f, 0.55f, 0.2f));
            return true;
        }
    }
}
