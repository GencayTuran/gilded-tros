using GildedTros.App.Abstractions;
using GildedTros.App.Domain;
using System;
using System.Linq;

namespace GildedTros.App.ItemStrategies
{
    internal class TicketStrategy(Item item) : StrategyBase(item)
    {
        private readonly Item _item = item;

        internal override void UpdateQuality()
        {
            _item.Quality = _item.SellIn switch
            {
                <= 0 => 0,
                <= 5 => _item.Quality + 3,
                <= 10 => _item.Quality + 2,
                _ => _item.Quality++
            };

        }
    }
}
