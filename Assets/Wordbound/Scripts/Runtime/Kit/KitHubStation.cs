using UnityEngine;

namespace Wordbound.Kit
{
    /// <summary>
    /// Placeholder interaction for the rest-hub stations (library, shop, pet station). Press E nearby.
    /// Replace the bodies of these methods with real UI when the shop and pet systems are built.
    /// </summary>
    public class KitHubStation : MonoBehaviour, IInteractable
    {
        public enum Kind { Library, Shop, PetStation }
        public Kind kind = Kind.Library;

        public string InteractPrompt
        {
            get
            {
                switch (kind)
                {
                    case Kind.Shop: return "E: Browse the shop";
                    case Kind.PetStation: return "E: Visit the pet station";
                    default: return "E: Read the word records";
                }
            }
        }

        public void Interact(GameObject player)
        {
            switch (kind)
            {
                case Kind.Library:
                {
                    var journal = VocabularyService.Journal;
                    var db = VocabularyService.Database;
                    MessageFeed.Post($"Word Records: you have discovered {journal.DiscoveredCount} of {db.Count} words.", MessageFeed.Learn, 6f);
                    if (db.Count > 0)
                    {
                        var entry = db.All[UnityEngine.Random.Range(0, db.Count)];
                        MessageFeed.Post($"Word of the moment: {entry.Word.ToUpperInvariant()} ({entry.PartOfSpeech}) - {entry.Definition}", MessageFeed.Hint, 8f);
                    }
                    break;
                }
                case Kind.Shop:
                    MessageFeed.Post("\"Dictionaries, Synonym Scrolls, Antonym Mirrors... the shop opens soon!\"", MessageFeed.Info, 6f);
                    break;
                case Kind.PetStation:
                {
                    var pet = FindFirstObjectByType<PetCompanion>();
                    MessageFeed.Post(pet != null
                        ? $"{pet.petName} curls up happily. (Pet raising and equipment will live here.)"
                        : "An empty pet bed. Find a pet in the dungeons!", MessageFeed.Info, 6f);
                    break;
                }
            }
        }
    }
}
