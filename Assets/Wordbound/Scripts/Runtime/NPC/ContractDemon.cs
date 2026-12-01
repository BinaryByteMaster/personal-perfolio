using UnityEngine;

namespace Wordbound
{
    /// <summary>
    /// The Contract Demon offers vocabulary challenges in exchange for rare items and temporary
    /// "contract skills". Press E nearby.
    /// </summary>
    public class ContractDemon : MonoBehaviour, IInteractable
    {
        public int questions = 3;
        public int minDifficulty = 1;
        public int maxDifficulty = 3;
        public float cooldownSeconds = 30f;

        float _readyAt;

        public string InteractPrompt => Time.time >= _readyAt
            ? "E: Make a contract (word challenge)"
            : $"The demon is resting ({Mathf.CeilToInt(_readyAt - Time.time)}s)";

        public void Interact(GameObject player)
        {
            if (Time.time < _readyAt || ChallengeSession.IsOpen) return;
            _readyAt = Time.time + cooldownSeconds;
            MessageFeed.Post("\"Words are power, little wizard. Prove you know them...\"", new Color(0.85f, 0.6f, 1f));
            ChallengeSession.Begin(player, questions, minDifficulty, maxDifficulty, "Contract Demon",
                correct => GiveRewards(player, correct, questions, 1f));
        }

        /// <summary>XP per correct answer; a perfect run adds a rare item and a contract skill.</summary>
        public static void GiveRewards(GameObject player, int correct, int total, float multiplier)
        {
            var progress = player.GetComponent<PlayerProgress>();
            if (progress != null && correct > 0) progress.AddXp(12f * correct * multiplier);

            if (correct >= total)
            {
                var values = (VocabItemType[])System.Enum.GetValues(typeof(VocabItemType));
                player.GetComponent<Inventory>()?.Add(values[Random.Range(0, values.Length)]);
                var buffs = player.GetComponent<PlayerBuffs>();
                if (buffs != null) buffs.fluencyUntil = Time.time + 45f;
                MessageFeed.Post("Contract sealed! Contract skill: Fluency for 45s.", MessageFeed.Good, 6f);
            }
            else if (correct == 0)
            {
                MessageFeed.Post("\"Ha! Study your words and return.\"", new Color(0.85f, 0.6f, 1f));
            }
            else
            {
                MessageFeed.Post($"Partial contract: {correct}/{total}. XP gained.", MessageFeed.Info);
            }
        }
    }
}
