using System.Collections.Generic;
using GildedRose.Console;
using Xunit;

namespace GildedRose.Tests;

/// <summary>
/// Characterization tests: they pin the behaviour of <see cref="Program.UpdateQuality"/> as it
/// stands today so the Phase 3 refactor can be verified as behaviour-preserving.
///
/// NOTE: the "Conjured" rows here assert the CURRENT (legacy) behaviour, in which a Conjured item
/// is treated as an ordinary item. Phase 4 introduces the real Conjured rule and updates
/// <see cref="ConjuredItemsTests"/> accordingly.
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

        Assert.Equal(new[] { (8, 18), (0, 2), (3, 5), (0, 80), (13, 22), (1, 4) },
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
/// Phase 2: asserts the CURRENT behaviour — a Conjured item is treated exactly like a normal item.
/// Phase 4 replaces these expectations with the real "degrades twice as fast" rule.
/// </summary>
public class ConjuredItemsTests
{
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
    [InlineData(3, 6, 1, 2, 5)]      // legacy: behaves as a normal item (-1/day)
    [InlineData(0, 6, 1, -1, 4)]     // legacy: -2/day after sell-by (normal rule)
    [InlineData(3, 6, 4, -1, 1)]
    public void Conjured_currently_behaves_like_a_normal_item(int sellIn, int quality, int days, int expSellIn, int expQuality)
    {
        var item = Age(ConjuredCake, sellIn, quality, days);
        Assert.Equal(expSellIn, item.SellIn);
        Assert.Equal(expQuality, item.Quality);
    }
}
