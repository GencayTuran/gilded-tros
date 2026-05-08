using GildedTros.App.Domain;

namespace GildedTros.App.Abstractions
{
    internal abstract class StrategyBase(Item item)
    {
        private readonly Item _item = item;

        internal abstract void UpdateQuality();

        internal virtual void NormalizeQuality()
        {
            _item.Quality = _item.Quality < 0 ? 0 : _item.Quality;
            _item.Quality = _item.Quality > 50 ? 50 : _item.Quality;
        }

        internal protected virtual void ReduceSellInDays(int days)
        {
            _item.SellIn -= days;
        }

        internal protected bool SellDateHasPassed() => _item.SellIn <= 0;
    }
}
