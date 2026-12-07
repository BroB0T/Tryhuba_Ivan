namespace SkiResort;

public abstract class Equipment
{
    public string Name { get; protected set; }
    public EquipmentKind Kind { get; protected set; }
    public decimal PricePerDay { get; protected set; }
    public string ImageFile { get; protected set; }
    public double MatchPercent { get; private set; }

    protected abstract double ComputeMatch(SkierParams skier);
    public abstract string Describe();

    public void UpdateMatch(SkierParams skier)
    {
        double match = ComputeMatch(skier);

        if (match < 0)
        {
            match = 0;
        }

        if (match > 100)
        {
            match = 100;
        }

        MatchPercent = Math.Round(match, 1);
    }

    protected static double RangeScore(double value, double min, double max, double penalty)
    {
        double difference = 0;

        if (value < min)
        {
            difference = min - value;
        }
        else if (value > max)
        {
            difference = value - max;
        }

        double score = 100 - difference * penalty;

        return score;
    }
}

