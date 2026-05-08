using GildedTros.App.Domain;
using GildedTros.App.Interfaces;
using System;

namespace GildedTros.App.ItemStrategies
{
    internal class MaturingStrategy(Item item) : IUpdateStrategy
    {
        private readonly Item _item = item;

        public void Update()
        {
            throw new NotImplementedException();
        }
    }
}
