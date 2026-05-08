using GildedTros.App.Abstractions;
using GildedTros.App.Domain;

namespace GildedTros.App.ItemStrategies
{
    internal class LegendaryStrategy(Item item) : StrategyBase(item)
    {
        private readonly Item _item = item;

        internal override void UpdateQuality()
        {
            _item.Quality = 80;
        }

        internal override void NormalizeQuality()
        {
            // skip on legendary items
        }

        protected internal override void ReduceSellInDays(int days)
        {
            // skip on legendary items
        }
    }
}
