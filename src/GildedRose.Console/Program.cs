using System.Collections.Generic;

namespace GildedRose.Console;

public class Program
{
    public IList<Item> Items = new List<Item>();

    static void Main(string[] args)
    {
        System.Console.WriteLine("OMGHAI!");

        var app = new Program()
                      {
                          Items = new List<Item>
                                      {
                                          new Item {Name = "+5 Dexterity Vest", SellIn = 10, Quality = 20},
                                          new Item {Name = "Aged Brie", SellIn = 2, Quality = 0},
                                          new Item {Name = "Elixir of the Mongoose", SellIn = 5, Quality = 7},
                                          new Item {Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80},
                                          new Item
                                              {
                                                  Name = "Backstage passes to a TAFKAL80ETC concert",
                                                  SellIn = 15,
                                                  Quality = 20
                                              },
                                          new Item {Name = "Conjured Mana Cake", SellIn = 3, Quality = 6}
                                      }

                      };

        app.UpdateQuality();

        System.Console.ReadKey();
    }

    private const int MinQuality = 0;
    private const int MaxQuality = 50;

    public void UpdateQuality()
    {
        foreach (var item in Items)
        {
            UpdateItem(item);
        }
    }

    private static void UpdateItem(Item item)
    {
        switch (Categorize(item.Name))
        {
            case Category.Legendary:
                // "Sulfuras" never has to be sold and never changes.
                return;

            case Category.AgedBrie:
                item.SellIn--;
                Increase(item, item.SellIn < 0 ? 2 : 1);
                break;

            case Category.BackstagePass:
                item.SellIn--;
                if (item.SellIn < 0)
                {
                    item.Quality = MinQuality; // worthless once the concert has passed
                }
                else if (item.SellIn < 5)
                {
                    Increase(item, 3);
                }
                else if (item.SellIn < 10)
                {
                    Increase(item, 2);
                }
                else
                {
                    Increase(item, 1);
                }

                break;

            case Category.Conjured:
                // "Conjured" items degrade twice as fast as normal items.
                item.SellIn--;
                Decrease(item, item.SellIn < 0 ? 4 : 2);
                break;

            default: // Category.Normal
                item.SellIn--;
                Decrease(item, item.SellIn < 0 ? 2 : 1);
                break;
        }
    }

    private static Category Categorize(string name) => name switch
    {
        "Aged Brie" => Category.AgedBrie,
        "Backstage passes to a TAFKAL80ETC concert" => Category.BackstagePass,
        "Sulfuras, Hand of Ragnaros" => Category.Legendary,
        _ when name.Contains("Conjured") => Category.Conjured,
        _ => Category.Normal,
    };

    private static void Increase(Item item, int amount)
    {
        if (item.Quality < MaxQuality)
        {
            item.Quality = System.Math.Min(MaxQuality, item.Quality + amount);
        }
    }

    private static void Decrease(Item item, int amount)
    {
        if (item.Quality > MinQuality)
        {
            item.Quality = System.Math.Max(MinQuality, item.Quality - amount);
        }
    }

    private enum Category
    {
        Normal,
        AgedBrie,
        BackstagePass,
        Legendary,
        Conjured,
    }
}

public class Item
{
    public string Name { get; set; } = "";

    public int SellIn { get; set; }

    public int Quality { get; set; }
}
