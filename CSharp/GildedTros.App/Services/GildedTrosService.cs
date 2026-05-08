using GildedTros.App.Abstractions;
using GildedTros.App.Domain;
using GildedTros.App.Enums;
using GildedTros.App.Helpers;
using GildedTros.App.ItemStrategies;
using System.Collections.Generic;

namespace GildedTros.App.Services
{
    public class GildedTrosService(IList<Item> items)
    {
        private readonly IList<Item> _items = items;

        public void ProcessItems()
        {
            foreach (Item item in _items)
            {
                ItemType itemType = ItemClassifier.Classify(item);

                StrategyBase strategy = AssignStrategy(item, itemType);
                strategy.UpdateQuality();
                strategy.NormalizeQuality();
                strategy.ReduceSellInDays(1);
            }
        }

        private static StrategyBase AssignStrategy(Item item, ItemType itemType)
        {
            return itemType switch
            {
                ItemType.Normal => new NormalStrategy(item),
                ItemType.Maturing => new MaturingStrategy(item),
                ItemType.Legendary => new LegendaryStrategy(item),
                ItemType.Ticket => new TicketStrategy(item),
                ItemType.Smelly => new SmellyStrategy(item),
                _ => new NormalStrategy(item)
            };
        }
    }
}
