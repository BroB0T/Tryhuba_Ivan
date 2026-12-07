namespace SkiResort;

public class Pole : Equipment
{
    public int LengthCm { get; }

    public Pole(string name, int lengthCentimeters, decimal pricePerDay, string imageFile)
    {
        Name = name;
        Kind = EquipmentKind.Poles;
        LengthCm = lengthCentimeters;
        PricePerDay = pricePerDay;
        ImageFile = imageFile;
    }

    protected override double ComputeMatch(SkierParams skier)
    {
        double recommendedLength = skier.HeightCm * 0.7;
        double lengthDifference = Math.Abs(LengthCm - recommendedLength);
        double penalty = lengthDifference * 4;

        double match = 100 - penalty;

        return match;
    }

    public override string Describe()
    {
        string lengthString = "Length " + LengthCm + " cm";
        string priceString = "$ " + PricePerDay + " / day";

        return lengthString + "\n" + priceString;
    }
}