namespace SkiResort;


public class Ski : Equipment
{
    public int LengthCm { get; }
    public int MinWeightKg { get; }
    public int MaxWeightKg { get; }
    public SkillLevel MinLevel { get; }
    public SkillLevel MaxLevel { get; }

    public Ski(
        string name,
        int lengthCentimeters,
        int minWeightKilograms,
        int maxWeightKilograms,
        SkillLevel minLevel,
        SkillLevel maxLevel,
        decimal pricePerDay,
        string imageFile)
    {
        Name = name;
        Kind = EquipmentKind.Skis;
        LengthCm = lengthCentimeters;
        MinWeightKg = minWeightKilograms;
        MaxWeightKg = maxWeightKilograms;
        MinLevel = minLevel;
        MaxLevel = maxLevel;
        PricePerDay = pricePerDay;
        ImageFile = imageFile;
    }

    protected override double ComputeMatch(SkierParams skier)
    {
        double weightScore = RangeScore(skier.WeightKg, MinWeightKg, MaxWeightKg, 4);

        double skierLevel = (int)skier.Level;
        double minLevel = (int)MinLevel;
        double maxLevel = (int)MaxLevel;

        double levelScore = RangeScore(skierLevel, minLevel, maxLevel,
            40);

        double weightResult = weightScore * 0.6;
        double levelResult = levelScore * 0.4;

        double totalMatch = weightResult + levelResult;

        return totalMatch;
    }

    public override string Describe()
    {
        string lengthString = LengthCm + " cm";
        string weightString = MinWeightKg + "-" + MaxWeightKg + " kg";
        string levelString = MinLevel + "-" + MaxLevel;
        string priceString = "$ " + PricePerDay + "/day";

        return lengthString + " | " + weightString + "\n" + levelString + " | " + priceString;
    }
}