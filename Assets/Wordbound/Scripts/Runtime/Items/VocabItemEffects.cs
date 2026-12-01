using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Wordbound.Core;

namespace Wordbound
{
    /// <summary>
    /// What each vocabulary item does. Items act on the open challenge when there is one,
    /// otherwise on combat. Returns true when the item was consumed.
    /// </summary>
    public static class VocabItemEffects
    {
        public static bool Use(VocabItemType type, GameObject player)
        {
            var buffs = player.GetComponent<PlayerBuffs>();
            var session = ChallengeSession.Current;
            bool inChallenge = ChallengeSession.IsOpen && session != null;
            var db = VocabularyService.Database;
            var journal = VocabularyService.Journal;

            switch (type)
            {
                case VocabItemType.Dictionary:
                {
                    if (inChallenge)
                    {
                        var w = session.Challenge.Subject;
                        MessageFeed.Post($"Dictionary: {w.Word.Substring(0, 1)}... ({w.PartOfSpeech}) {w.Definition}", MessageFeed.Learn, 8f);
                        return true;
                    }
                    var enemy = NearestTelegraphing(player.transform.position);
                    if (enemy != null && enemy.CurrentAttackWord != null)
                    {
                        var e = enemy.CurrentAttackWord;
                        var opp = db.CastableAntonymsOf(e.Word);
                        MessageFeed.Post($"{e.Word.ToUpperInvariant()}: {e.Definition}", MessageFeed.Learn, 8f);
                        if (opp.Count > 0)
                            MessageFeed.Post("Opposites you can cast: " + string.Join(", ", opp.ConvertAll(x => x.Word)), MessageFeed.Hint, 8f);
                        return true;
                    }
                    // Nothing to look up: teach two new words instead.
                    var unknown = db.Where(x => !journal.IsDiscovered(x.Word) && !x.IsModifier);
                    if (unknown.Count == 0) { MessageFeed.Post("You already know every word!", MessageFeed.Good); return false; }
                    for (int i = 0; i < 2 && unknown.Count > 0; i++)
                    {
                        var pick = unknown[Random.Range(0, unknown.Count)];
                        unknown.Remove(pick);
                        MessageFeed.Post($"{pick.Word} ({pick.Element} {pick.Intent}): {pick.Definition}", MessageFeed.Learn, 9f);
                    }
                    return true;
                }

                case VocabItemType.SynonymScroll:
                {
                    buffs.synonymScrollUntil = Time.time + 20f;
                    string last = VocabularyService.Engine.History.LastWord;
                    if (last != null && db.TryGet(last, out var entry))
                    {
                        var castable = new List<string>();
                        foreach (var s in entry.Synonyms) if (db.TryGet(s, out _)) castable.Add(s);
                        MessageFeed.Post($"Synonyms of '{last}': " + string.Join(", ", entry.Synonyms), MessageFeed.Learn, 8f);
                        if (castable.Count > 0) MessageFeed.Post("Chain one of these next: " + string.Join(", ", castable), MessageFeed.Hint, 8f);
                    }
                    else MessageFeed.Post("Synonym chains count double for 20s. Cast a word, then a word that means the same!", MessageFeed.Hint);
                    return true;
                }

                case VocabItemType.AntonymMirror:
                    buffs.mirrorCharges++;
                    MessageFeed.Post("The mirror will reflect the next attack word.", MessageFeed.Hint);
                    return true;

                case VocabItemType.GrammarShield:
                    if (inChallenge) session.Challenge.ShieldCharges++;
                    buffs.grammarCharges += 3;
                    MessageFeed.Post("Grammar Shield: typos are forgiven.", MessageFeed.Hint);
                    return true;

                case VocabItemType.LetterCrystal:
                {
                    if (inChallenge)
                    {
                        bool ok = session.Challenge.RevealLetter(new System.Random());
                        if (!ok) MessageFeed.Post("No letters left to reveal.", MessageFeed.Hint);
                        return ok;
                    }
                    var enemy = NearestTelegraphing(player.transform.position);
                    if (enemy == null || enemy.CurrentAttackWord == null)
                    {
                        MessageFeed.Post("Use it when an enemy shouts a word, or during a challenge.", MessageFeed.Hint);
                        return false;
                    }
                    var opp = db.CastableAntonymsOf(enemy.CurrentAttackWord.Word);
                    if (opp.Count == 0) return false;
                    MessageFeed.Post($"Opposite of {enemy.CurrentAttackWordText.ToUpperInvariant()}: {Pattern(opp[0].Word)}", MessageFeed.Learn, 8f);
                    return true;
                }

                case VocabItemType.Hourglass:
                    if (inChallenge) session.AddTime(10f);
                    else buffs.hourglassUntil = Time.time + 30f;
                    MessageFeed.Post("Time stretches...", MessageFeed.Hint);
                    return true;

                case VocabItemType.FluencyPotion:
                    buffs.fluencyUntil = Time.time + 30f;
                    MessageFeed.Post("Fluency! Word attacks +30%.", MessageFeed.Good);
                    return true;

                case VocabItemType.ExperienceTome:
                    buffs.xpTomeUntil = Time.time + 60f;
                    MessageFeed.Post("Experience Tome: +50% XP.", MessageFeed.Good);
                    return true;

                case VocabItemType.PhoenixFeather:
                    MessageFeed.Post("The Phoenix Feather works by itself when you fall.", MessageFeed.Hint);
                    return false;

                case VocabItemType.ContractScroll:
                    if (inChallenge) return false;
                    ChallengeSession.Begin(player, questions: 3, minDifficulty: 2, maxDifficulty: 5,
                        title: "Contract Scroll", onFinished: correct => ContractDemon.GiveRewards(player, correct, 3, 1.5f));
                    return true;

                case VocabItemType.TranslationRune:
                    buffs.translationUntil = Time.time + 60f;
                    MessageFeed.Post("Translation Rune active. New words show a translation when one exists.", MessageFeed.Hint);
                    return true;

                case VocabItemType.WordChest:
                {
                    var unknown = db.Where(x => !journal.IsDiscovered(x.Word) && !x.IsModifier);
                    if (unknown.Count > 0)
                    {
                        var pick = unknown[Random.Range(0, unknown.Count)];
                        journal.Discover(pick.Word);
                        VocabularyService.SaveJournal();
                        MessageFeed.Post($"Word Chest teaches you '{pick.Word}' ({pick.Element} {pick.Intent}): {pick.Definition}", MessageFeed.Learn, 10f);
                    }
                    var values = (VocabItemType[])System.Enum.GetValues(typeof(VocabItemType));
                    VocabItemType reward;
                    do reward = values[Random.Range(0, values.Length)]; while (reward == VocabItemType.WordChest);
                    player.GetComponent<Inventory>().Add(reward);
                    return true;
                }
            }
            return false;
        }

        static EnemyBrain NearestTelegraphing(Vector3 from)
        {
            EnemyBrain best = null;
            float bestDist = float.MaxValue;
            foreach (var e in EnemyBrain.Active)
            {
                if (!e.IsTelegraphing) continue;
                float d = Vector3.Distance(from, e.transform.position);
                if (d < bestDist) { bestDist = d; best = e; }
            }
            return best;
        }

        /// <summary>"extinguish" -> "e x _ i _ g _ i s h": every other hidden letter.</summary>
        static string Pattern(string word)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < word.Length; i++)
            {
                sb.Append(i == 0 || i % 2 == 1 ? word[i] : '_');
                if (i < word.Length - 1) sb.Append(' ');
            }
            return sb.ToString();
        }
    }
}
