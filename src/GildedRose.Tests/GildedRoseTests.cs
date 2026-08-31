using System.Collections.Generic;
using GildedRose.Console;
using Xunit;

namespace GildedRose.Tests;

/// <summary>
/// Characterization tests: they pin the behaviour of <see cref="Program.UpdateQuality"/> as it
/// stands today so the Phase 3 refactor can be verified as behaviour-preserving.
///
/// The "Conjured" rule now lives in <see cref="ConjuredItemsTests"/>; the sample-inventory
/// snapshot below reflects it (item 6 degrades twice as fast).
/// </summary>
public class GildedRoseTests
{
    private const string Vest = "+5 Dexterity Vest";
    private const string Elixir = "Elixir of the Mongoose";
    private const string Brie = "Aged Brie";
    private const string Sulfuras = "Sulfuras, Hand of Ragnaros";
    private const string Backstage = "Backstage passes to a TAFKAL80ETC concert";
    private const string ConjuredCake = "Conjured Mana Cake";

    private static Item Age(string name, int sellIn, int quality, int days)
    {
        var item = new Item { Name = name, SellIn = sellIn, Quality = quality };
        var app = new Program { Items = new List<Item> { item } };
        for (var d = 0; d < days; d++)
        {
            app.UpdateQuality();
        }

        return item;
    }

    [Theory]
    // normal item: -1/day before sell-by
    [InlineData(Vest, 10, 20, 1, 9, 19)]
    [InlineData(Vest, 10, 20, 5, 5, 15)]
    // normal item: -2/day once sell-by has passed
    [InlineData(Vest, 0, 10, 1, -1, 8)]
    // quality never goes negative (and only drops by the steps that fit)
    [InlineData(Vest, 0, 1, 1, -1, 0)]
    [InlineData(Vest, -5, 0, 1, -6, 0)]
    [InlineData(Elixir, 5, 7, 10, -5, 0)]
    public void Normal_items_degrade(string name, int sellIn, int quality, int days, int expSellIn, int expQuality)
    {
        var item = Age(name, sellIn, quality, days);
        Assert.Equal(expSellIn, item.SellIn);
        Assert.Equal(expQuality, item.Quality);
    }

    [Theory]
    [InlineData(2, 0, 1, 1, 1)]      // +1/day
    [InlineData(2, 0, 2, 0, 2)]
    [InlineData(2, 0, 3, -1, 4)]     // +2/day after sell-by
    [InlineData(0, 49, 1, -1, 50)]   // capped at 50
    [InlineData(0, 50, 1, -1, 50)]
    public void Aged_Brie_improves_with_age(int sellIn, int quality, int days, int expSellIn, int expQuality)
    {
        var item = Age(Brie, sellIn, quality, days);
        Assert.Equal(expSellIn, item.SellIn);
        Assert.Equal(expQuality, item.Quality);
    }

    [Theory]
    [InlineData(0, 80, 1)]
    [InlineData(-1, 80, 1)]
    [InlineData(5, 80, 10)]
    public void Sulfuras_never_changes(int sellIn, int quality, int days)
    {
        var item = Age(Sulfuras, sellIn, quality, days);
        Assert.Equal(sellIn, item.SellIn);
        Assert.Equal(quality, item.Quality);
    }

    [Theory]
    [InlineData(15, 20, 1, 14, 21)]  // >10 days: +1
    [InlineData(11, 20, 1, 10, 21)]
    [InlineData(10, 20, 1, 9, 22)]   // <=10 days: +2
    [InlineData(6, 20, 1, 5, 22)]
    [InlineData(5, 20, 1, 4, 23)]    // <=5 days: +3
    [InlineData(1, 20, 1, 0, 23)]
    [InlineData(0, 20, 1, -1, 0)]    // after the concert: worthless
    [InlineData(5, 48, 1, 4, 50)]    // capped at 50
    [InlineData(10, 49, 1, 9, 50)]
    public void Backstage_passes_appreciate_then_expire(int sellIn, int quality, int days, int expSellIn, int expQuality)
    {
        var item = Age(Backstage, sellIn, quality, days);
        Assert.Equal(expSellIn, item.SellIn);
        Assert.Equal(expQuality, item.Quality);
    }

    [Fact]
    public void Sample_inventory_after_two_days_matches_legacy_snapshot()
    {
        var app = new Program
        {
            Items = new List<Item>
            {
                new Item { Name = Vest, SellIn = 10, Quality = 20 },
                new Item { Name = Brie, SellIn = 2, Quality = 0 },
                new Item { Name = Elixir, SellIn = 5, Quality = 7 },
                new Item { Name = Sulfuras, SellIn = 0, Quality = 80 },
                new Item { Name = Backstage, SellIn = 15, Quality = 20 },
                new Item { Name = ConjuredCake, SellIn = 3, Quality = 6 },
            },
        };

        app.UpdateQuality();
        app.UpdateQuality();

        Assert.Equal(new[] { (8, 18), (0, 2), (3, 5), (0, 80), (13, 22), (1, 2) },
            Snapshot(app.Items));
    }

    private static (int SellIn, int Quality)[] Snapshot(IList<Item> items)
    {
        var result = new (int, int)[items.Count];
        for (var i = 0; i < items.Count; i++)
        {
            result[i] = (items[i].SellIn, items[i].Quality);
        }

        return result;
    }
}

/// <summary>
/// Phase 4: the new feature — "Conjured" items degrade in Quality twice as fast as normal items
/// (so -2/day before the sell-by date and -4/day after), never dropping below 0.
/// </summary>
public class ConjuredItemsTests
{
    private static Item Age(string name, int sellIn, int quality, int days)
    {
        var item = new Item { Name = name, SellIn = sellIn, Quality = quality };
        var app = new Program { Items = new List<Item> { item } };
        for (var d = 0; d < days; d++)
        {
            app.UpdateQuality();
        }

        return item;
    }

    [Theory]
    [InlineData("Conjured Mana Cake", 3, 6, 1, 2, 4)]   // -2/day before sell-by
    [InlineData("Conjured Mana Cake", 0, 6, 1, -1, 2)]  // -4/day after sell-by
    [InlineData("Conjured Mana Cake", 3, 10, 4, -1, 0)] // 10 -> 8 -> 6 -> 4 -> 0 (last day is post sell-by)
    [InlineData("Conjured Widget", 5, 20, 1, 4, 18)]    // rule keys off the word "Conjured", not the exact name
    public void Conjured_items_degrade_twice_as_fast(string name, int sellIn, int quality, int days, int expSellIn, int expQuality)
    {
        var item = Age(name, sellIn, quality, days);
        Assert.Equal(expSellIn, item.SellIn);
        Assert.Equal(expQuality, item.Quality);
    }

    [Theory]
    [InlineData(0, 1, 1)]   // one day post sell-by would remove 4 -> clamped to 0
    [InlineData(2, 3, 1)]
    [InlineData(0, 0, 5)]
    public void Conjured_quality_never_goes_negative(int sellIn, int quality, int days)
    {
        var item = Age("Conjured Mana Cake", sellIn, quality, days);
        Assert.True(item.Quality >= 0);
    }
}
