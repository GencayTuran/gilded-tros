using GildedTros.App.Abstractions;
using GildedTros.App.Domain;

namespace GildedTros.App.ItemStrategies
{
    internal class MaturingStrategy(Item item) : StrategyBase(item)
    {
        private readonly Item _item = item;

        internal override void UpdateQuality()
        {
            if (SellDateHasPassed())
                _item.Quality += 2;
            else
                _item.Quality += 1;
        }
    }
}
