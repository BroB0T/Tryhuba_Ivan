namespace SkiResort;

public enum SkillLevel { Beginner = 1, Intermediate = 2, Advanced = 3, Expert = 4 }
public enum EquipmentKind { Boots, Skis, Poles }
public enum OrderMode { FullSet, PassOnly }


public class SkierParams
{
    public int HeightCm { get; set; }
    public int WeightKg { get; set; }
    public int ShoeSize { get; set; }
    public SkillLevel Level { get; set; }
}


public record ExtraService(string Name, decimal Price, bool PerNight)
{
    public decimal Cost(int nights) => PerNight ? Price * nights : Price;

    public string PriceLabel => Pricing.Money(Price) + (PerNight ? " / night" : " one-time");
}

public record ReceiptLine(string Description, decimal Amount);


public class Room
{
    public RoomType Type { get; set; }
    public int Floor { get; set; }
    public int Number { get; set; }
}


public class RoomType
{
    public string Name { get; }
    public string Title { get; }
    public string Info { get; }
    public string Image { get; }
    public decimal PricePerNight { get; }
    public int FirstIndex { get; }
    public int LastIndex { get; }

    public RoomType(string name, string title, string info, string image, decimal price, int first, int last)
    {
        Name = name; Title = title; Info = info; Image = image;
        PricePerNight = price; FirstIndex = first; LastIndex = last;
    }

    public override string ToString() => Name;
}


public class Order
{
    public static Order Current { get; set; } = new Order();

    public OrderMode Mode { get; set; }
    public SkierParams Skier { get; set; } = new SkierParams();
    public Dictionary<EquipmentKind, Equipment> SelectedEquipment { get; } = new();
    public Room Room { get; set; }
    public List<ExtraService> Services { get; set; } = new();
    public int Days { get; set; } = 1;
    public int ReceiptNumber { get; set; }
}
