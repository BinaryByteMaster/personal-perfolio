using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Wordbound.Core;

namespace Wordbound.Tests
{
    public class WordCastingTests
    {
        WordDatabase _db;
        WordCastingEngine _engine;

        [SetUp]
        public void SetUp()
        {
            _db = TestWords.Small();
            _engine = new WordCastingEngine(_db, new WordJournal(() => 0));
        }

        [Test]
        public void KnownWordCastsWithItsIntentAndElement()
        {
            var r = _engine.Evaluate("Blaze!");
            Assert.IsTrue(r.Success);
            Assert.AreEqual("blaze", r.Core.Word);
            Assert.AreEqual(SpellIntent.Attack, r.Intent);
            Assert.AreEqual(Element.Fire, r.Element);
            Assert.Greater(r.Power, 0f);
            Assert.Greater(r.ManaCost, 0f);
        }

        [Test]
        public void UnknownWordFizzles()
        {
            var r = _engine.Evaluate("banana");
            Assert.IsFalse(r.Success);
            Assert.AreEqual(ParseStatus.UnknownWord, r.ParseStatus);
            StringAssert.Contains("banana", r.FizzleReason);
        }

        [Test]
        public void HarderWordsHitHarder()
        {
            var easy = _engine.Evaluate("flare");
            var hard = _engine.Evaluate("inferno");
            Assert.Greater(hard.Power, easy.Power * 1.5f);
        }

        [Test]
        public void TypoOnLongWordStillCastsButWeakerAndShowsCorrection()
        {
            var exact = _engine.Evaluate("blizzard");
            var typo = _engine.Evaluate("blizard");
            Assert.IsTrue(typo.Success);
            Assert.AreEqual("blizzard", typo.Core.Word);
            Assert.Less(typo.Power, exact.Power);
            Assert.AreEqual(1, typo.SpellingCorrections.Count);
            StringAssert.Contains("blizard → blizzard", typo.SpellingCorrections[0]);
        }

        [Test]
        public void GrammarShieldForgivesTypoPower()
        {
            var exact = _engine.Evaluate("blizzard");
            var forgiven = _engine.Evaluate("blizard", new CastModifiers { ForgiveTypos = true });
            Assert.AreEqual(exact.Power, forgiven.Power, 0.01f);
            Assert.AreEqual(1, forgiven.SpellingCorrections.Count, "still teaches the spelling");
        }

        [Test]
        public void ShortWordsMustBeExact()
        {
            Assert.IsFalse(_engine.Evaluate("zop").Success);
        }

        [Test]
        public void RepeatingAWordWeakensIt()
        {
            var first = Cast("blaze");
            var second = Cast("blaze");
            var third = Cast("blaze");
            Assert.Less(second.Power, first.Power);
            Assert.Less(third.Power, second.Power);
        }

        [Test]
        public void SynonymChainBuildsPower()
        {
            Cast("blaze");
            var chained = Cast("inferno");
            Assert.AreEqual(1, chained.SynonymChain);

            var freshEngine = new WordCastingEngine(_db, new WordJournal(() => 0));
            freshEngine.Journal.Discover("inferno"); // remove the discovery bonus difference
            _engine.Journal.Discover("inferno");
            var unchained = freshEngine.Evaluate("inferno");
            Assert.Greater(chained.Power, unchained.Power);
        }

        [Test]
        public void SynonymScrollDoublesChainBonus()
        {
            Cast("blaze");
            var normal = _engine.Evaluate("inferno");
            var scrolled = _engine.Evaluate("inferno", new CastModifiers { DoubleSynonymBonus = true });
            Assert.Greater(scrolled.Power, normal.Power);
        }

        [Test]
        public void FirstCastIsADiscovery()
        {
            var first = Cast("mend");
            var second = _engine.Evaluate("mend");
            Assert.IsTrue(first.IsDiscovery);
            Assert.IsFalse(second.IsDiscovery);
        }

        [Test]
        public void ModifiersShapeTheSpell()
        {
            var plain = _engine.Evaluate("blaze");
            var fierce = _engine.Evaluate("fierce blaze");
            var vast = _engine.Evaluate("blaze vast");
            var twin = _engine.Evaluate("twin blaze");

            Assert.Greater(fierce.Power, plain.Power);
            Assert.Greater(fierce.ManaCost, plain.ManaCost);
            Assert.Greater(vast.AreaRadius, 0f);
            Assert.AreEqual(2, twin.ProjectileCount);
            Assert.AreEqual("fierce blaze", fierce.DisplayPhrase);
        }

        [Test]
        public void ModifierAloneOrTwoCoreWordsFizzle()
        {
            Assert.AreEqual(ParseStatus.NoCoreWord, _engine.Evaluate("fierce").ParseStatus);
            Assert.AreEqual(ParseStatus.TooManyCoreWords, _engine.Evaluate("blaze zap").ParseStatus);
            Assert.AreEqual(ParseStatus.TooManyModifiers, _engine.Evaluate("fierce vast twin blaze").ParseStatus);
        }

        [Test]
        public void FluencyPotionBoostsPowerButNotMana()
        {
            var plain = _engine.Evaluate("blaze");
            var potion = _engine.Evaluate("blaze", new CastModifiers { PowerMultiplier = 1.3f });
            Assert.AreEqual(plain.Power * 1.3f, potion.Power, 0.2f);
            Assert.AreEqual(plain.ManaCost, potion.ManaCost, 0.01f);
        }

        [Test]
        public void PetOfSameElementResonates()
        {
            var plain = _engine.Evaluate("blaze");
            var pet = _engine.Evaluate("blaze", new CastModifiers { CompanionElement = Element.Fire });
            Assert.Greater(pet.Power, plain.Power);
        }

        [Test]
        public void AntonymOfEnemyWordIsAPerfectCounter()
        {
            var ignite = _db.Get("ignite");
            Assert.AreEqual(CounterKind.Antonym, CounterJudge.Judge(_engine.Evaluate("douse"), ignite, _db));

            var shatter = _db.Get("shatter");
            Assert.AreEqual(CounterKind.Antonym, CounterJudge.Judge(_engine.Evaluate("mend"), shatter, _db),
                "even a heal counters when it is the opposite word");
        }

        [Test]
        public void StrongElementIsANormalCounter()
        {
            var blaze = _db.Get("blaze");
            var spell = _engine.Evaluate("blizzard"); // Ice is weak to Fire, so no counter
            Assert.AreEqual(CounterKind.None, CounterJudge.Judge(spell, blaze, _db));
            var water = _engine.Evaluate("douse");
            Assert.AreEqual(CounterKind.Element, CounterJudge.Judge(water, blaze, _db));
        }

        [Test]
        public void ElementChartMultipliers()
        {
            Assert.Greater(ElementChart.DamageMultiplier(Element.Water, Element.Fire), 1f);
            Assert.Less(ElementChart.DamageMultiplier(Element.Fire, Element.Water), 1f);
            Assert.AreEqual(1f, ElementChart.DamageMultiplier(Element.Arcane, Element.Fire));
        }

        [Test]
        public void JournalTracksMastery()
        {
            var journal = new WordJournal(() => 0);
            JournalUpdate last = default;
            for (int i = 0; i < 3; i++) last = journal.RecordCast("blaze", false);
            Assert.AreEqual(1, journal.MasteryOf("blaze"));
            Assert.IsTrue(last.MasteryIncreased);

            var save = journal.ToSave();
            var loaded = new WordJournal(() => 0);
            loaded.Load(save);
            Assert.AreEqual(1, loaded.MasteryOf("BLAZE"));
        }

        [Test]
        public void ChallengesAreAnswerable()
        {
            var gen = new ChallengeGenerator(_db, new System.Random(42));
            var syn = gen.Build(ChallengeType.PickSynonym, _db.Get("blaze"));
            Assert.AreEqual(4, syn.Options.Count);
            Assert.IsTrue(syn.Check(syn.Answers[0]));
            Assert.IsFalse(syn.Check("zap"));

            var missing = gen.Build(ChallengeType.MissingLetters, _db.Get("blizzard"));
            Assert.IsTrue(missing.Check("Blizzard"));
            int hiddenBefore = CountHidden(missing.Pattern);
            Assert.IsTrue(missing.RevealLetter(new System.Random(1)));
            Assert.AreEqual(hiddenBefore - 1, CountHidden(missing.Pattern));
        }

        [Test]
        public void StarterVocabularyLoadsCleanly()
        {
            string path = TestWords.StarterJsonPath();
            Assert.IsNotNull(path, "starter_words.json not found");
            var file = TestWords.ParseList(File.ReadAllText(path));
            var db = new WordDatabase();
            var warnings = new List<string>();
            db.AddRange(file.words, warnings);

            Assert.IsEmpty(warnings, string.Join("\n", warnings));
            Assert.GreaterOrEqual(db.Count, 100);
            foreach (SpellIntent intent in System.Enum.GetValues(typeof(SpellIntent)))
                Assert.IsNotEmpty(db.Where(e => e.Intent == intent), $"no {intent} words");

            // Every enemy attack word must be counterable by at least one castable antonym.
            foreach (var enemyWord in db.Where(e => ((List<string>)e.Tags).Contains("enemy")))
                Assert.IsNotEmpty(db.CastableAntonymsOf(enemyWord.Word), $"'{enemyWord.Word}' has no castable antonym");

            // Every word should be castable without typos colliding into a different word.
            var engine = new WordCastingEngine(db, new WordJournal(() => 0));
            foreach (var e in db.All)
            {
                if (e.IsModifier) continue;
                var r = engine.Evaluate(e.Word);
                Assert.IsTrue(r.Success, e.Word);
                Assert.AreEqual(e.Word, r.Core.Word);
            }
        }

        SpellResult Cast(string phrase)
        {
            var r = _engine.Evaluate(phrase);
            Assert.IsTrue(r.Success, r.FizzleReason);
            _engine.Commit(r);
            return r;
        }

        static int CountHidden(char[] pattern)
        {
            int n = 0;
            foreach (var c in pattern) if (c == '_') n++;
            return n;
        }
    }
}
