namespace SkiResort;

public class Boot : Equipment
{
    public int Size { get; }

    public Boot(string name, int size, decimal pricePerDay, string imageFile)
    {
        Name = name;
        Kind = EquipmentKind.Boots;
        Size = size;
        PricePerDay = pricePerDay;
        ImageFile = imageFile;
    }

    protected override double ComputeMatch(SkierParams skier)
    {
        double sizeDifference = Math.Abs(Size - skier.ShoeSize);
        double penalty = sizeDifference * 30;

        double match = 100 - penalty;

        return match;
    }

    public override string Describe()
    {
        string sizeString = "EU size " + Size;
        string priceString = "$ " + PricePerDay + " / day";

        return sizeString + "\n" + priceString;
    }
}