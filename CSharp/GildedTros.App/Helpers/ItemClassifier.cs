using GildedTros.App.Domain;
using GildedTros.App.Domain.Constants;
using GildedTros.App.Enums;

namespace GildedTros.App.Helpers
{
    internal static class ItemClassifier
    {
        internal static ItemType Classify(Item item)
        {
            return item.Name switch
            {
                ItemNames.GoodWine => ItemType.Maturing,
                ItemNames.BDawgKeychain => ItemType.Legendary,
                ItemNames.BackstageHaxx => ItemType.Ticket,
                ItemNames.BackstageReFactor => ItemType.Ticket,
                ItemNames.DuplicateCode => ItemType.Smelly,
                ItemNames.LongMethods => ItemType.Smelly,
                ItemNames.UglyVariableNames => ItemType.Smelly,
                _ => ItemType.Normal,
            };
        }
    }
}
