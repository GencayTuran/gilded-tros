using GildedTros.App.Domain;
using GildedTros.App.Services;
using System.Collections.Generic;
using Xunit;

namespace GildedTros.App
{
    public class GildedTrosTest
    {
        [Fact]
        public void UpdateQuality_degrades_quality_twice_as_fast_when_sellin_date_has_passed()
        {
            // Arrange
            IList<Item> items = [
                new Item { Name = "foo0", SellIn = 0, Quality = 50 },
                new Item { Name = "foo1", SellIn = -1, Quality = 50 },
                new Item { Name = "foo2", SellIn = 1, Quality = 50 },
            ];

            // Act
            GildedTrosService sut = new(items);
            sut.UpdateQuality();

            // Assert
            Assert.Equal(-1, items[0].SellIn);
            Assert.Equal(48, items[0].Quality);

            Assert.Equal(-2, items[1].SellIn);
            Assert.Equal(48, items[1].Quality);

            Assert.Equal(0, items[2].SellIn);
            Assert.Equal(49, items[2].Quality);
        }

        [Fact]
        public void UpdateQuality_cannot_set_quality_to_negative()
        {
            // Arrange
            IList<Item> items = [
                new Item { Name = "foo0", SellIn = 0, Quality = 0 },
                new Item { Name = "foo1", SellIn = -10, Quality = 0 },
                new Item { Name = "foo1", SellIn = -10, Quality = 0 },
            ];

            // Act
            GildedTrosService sut = new(items);
            sut.UpdateQuality();

            // Assert
            Assert.Equal(-1, items[0].SellIn);
            Assert.Equal(0, items[0].Quality);

            Assert.Equal(-11, items[1].SellIn);
            Assert.Equal(0, items[1].Quality);
        }

        [Fact]
        public void UpdateQuality_increases_maturing_items_in_quality()
        {
            // Arrange
            IList<Item> items = [
                new Item { Name = "foo0", SellIn = 10, Quality = 10 },
                new Item { Name = "Good Wine", SellIn = 10, Quality = 10 },
            ];

            // Act
            GildedTrosService sut = new(items);
            sut.UpdateQuality();

            // Assert
            // non-maturing item
            Assert.Equal(9, items[0].SellIn);
            Assert.Equal(9, items[0].Quality);

            // maturing item
            Assert.Equal(9, items[1].SellIn);
            Assert.Equal(11, items[1].Quality);
        }


        [Fact]
        public void UpdateQuality_never_increases_quality_over_50()
        {
            // Arrange
            IList<Item> items = [
                new Item { Name = "Good Wine", SellIn = 5, Quality = 50 },
                new Item { Name = "Backstage passes for Re:factor", SellIn = 10, Quality = 50 },
                new Item { Name = "Backstage passes for Re:factor", SellIn = 5, Quality = 50 },
            ];

            // Act
            GildedTrosService sut = new(items);
            sut.UpdateQuality();

            // Assert
            Assert.Equal(4, items[0].SellIn);
            Assert.Equal(50, items[0].Quality);

            Assert.Equal(9, items[1].SellIn);
            Assert.Equal(50, items[1].Quality);

            Assert.Equal(4, items[2].SellIn);
            Assert.Equal(50, items[2].Quality);
        }

        /// <summary>
        /// Tests if UpdateQuality ignores legendary items, because they do not increase or decrease in quality and do not have to be sold.
        /// </summary>
        [Fact]
        public void UpdateQuality_ignores_legendary_items()
        {
            // Arrange
            IList<Item> items = [
                new Item {Name = "B-DAWG Keychain", SellIn = 0, Quality = 80},
                new Item {Name = "B-DAWG Keychain", SellIn = -1, Quality = 80},
            ];

            // Act
            GildedTrosService sut = new(items);
            sut.UpdateQuality();

            // Assert
            Assert.Equal(0, items[0].SellIn);
            Assert.Equal(80, items[0].Quality);

            Assert.Equal(-1, items[1].SellIn);
            Assert.Equal(80, items[1].Quality);
        }

        /// <summary>
        /// "Backstage passes" for very interesting conferences increases in Quality as its SellIn value approaches;
        /// <list type="bullet">
        ///     <item>
        ///         Quality increases by 2 when there are 10 days or less and by 3 when there are 5 days or less but
        ///     </item>
        ///     <item>
        ///         Quality drops to 0 after the conference
        ///     </item>
        /// </list>
        /// </summary>
        [Fact]
        public void UpdateQuality_increases_quality_more_as_sellin_value_approaches()
        {
            // Arrange
            IList<Item> items = [
                new Item {Name = "Backstage passes for Re:factor", SellIn = 10, Quality = 40}, //incr by 2
                new Item {Name = "Backstage passes for HAXX", SellIn = 5, Quality = 40}, //incr by 3
                new Item {Name = "Backstage passes for HAXX", SellIn = 0, Quality = 40}, //set to 0
            ];

            // Act
            GildedTrosService sut = new(items);
            sut.UpdateQuality();

            // Assert
            Assert.Equal(9, items[0].SellIn);
            Assert.Equal(42, items[0].Quality);

            Assert.Equal(4, items[1].SellIn);
            Assert.Equal(43, items[1].Quality);

            Assert.Equal(-1, items[2].SellIn);
            Assert.Equal(0, items[2].Quality);
        }

        [Fact]
        public void UpdateQuality_decreases_smelly_items_quality_twice_as_fast()
        {
            // Arrange
            IList<Item> items = [
                new Item {Name = "Duplicate Code", SellIn = 10, Quality = 10},
                new Item {Name = "Long Methods", SellIn = 10, Quality = 10},
                new Item {Name = "Ugly Variable Names", SellIn = 10, Quality = 10}
            ];

            // Act
            GildedTrosService sut = new(items);
            sut.UpdateQuality();

            // Assert
            Assert.Equal(9, items[0].SellIn);
            Assert.Equal(8, items[0].Quality);

            Assert.Equal(9, items[1].SellIn);
            Assert.Equal(8, items[1].Quality);

            Assert.Equal(9, items[2].SellIn);
            Assert.Equal(8, items[2].Quality);
        }

        /// <summary>
        /// Tests if UpdateQuality decreases smelly items which have exceeded the SellIn value and thus degrading four times faster.
        /// <para>
        /// Further explanation: twice due to being a smelly item and twice due to exceeding SellIn value = -4 decrease 
        /// </para>
        /// </summary>
        [Fact]
        public void UpdateQuality_decreases_smelly_items_past_selldate_quality_four_times_as_faster()
        {
            // Arrange
            IList<Item> items = [
                new Item {Name = "Ugly Variable Names", SellIn = 0, Quality = 10}
            ];

            // Act
            GildedTrosService sut = new(items);
            sut.UpdateQuality();

            // Assert
            Assert.Equal(-1, items[0].SellIn);
            Assert.Equal(6, items[0].Quality);
        }
    }
}