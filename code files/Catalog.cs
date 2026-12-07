namespace SkiResort;

public static class Catalog
{
    public const decimal PassPricePerDay = 50m;

    public static readonly List<RoomType> RoomTypes = new()
{
        new RoomType("Standard", "Standard room",
            "A cozy room for a short stay: comfortable bed, work desk and a window with a mountain view.",
            "roomStandard.png", 60m, 9, 18),
        new RoomType("Comfort", "Comfort room",
            "More space and light: a large window, a rug and an armchair to relax after skiing.",
            "roomComfort.png", 100m, 4, 8),
        new RoomType("Luxury", "Luxury room",
            "Our best rooms: panoramic window, sofa area, premium bedding and a chandelier.",
            "roomLuxury.png", 180m, 1, 3),
    };

    public static readonly List<ExtraService> Services = new()
    {
        new ExtraService("Breakfast", 12m, true),
        new ExtraService("Spa access", 25m, true),
        new ExtraService("Airport transfer", 30m, false),
        new ExtraService("Late check-out", 15m, false),
    };

    public static List<Equipment> GetEquipment(EquipmentKind kind, SkierParams skier)
    {
        List<Equipment> items = kind switch
        {
            EquipmentKind.Boots => new List<Equipment>
            {
                new Boot("Boot EU 33", 33, 10m, "boot1"),
                new Boot("Boot EU 35", 35, 12m, "boot2"),
                new Boot("Boot EU 36", 36, 12m, "boot3"),
                new Boot("Boot EU 38", 38, 12m, "boot4"),
                new Boot("Boot EU 39", 39, 12m, "boot5"),
                new Boot("Boot EU 40", 40, 14m, "boot6"),
                new Boot("Boot EU 41", 41, 14m, "boot7"),
                new Boot("Boot EU 42", 42, 14m, "boot8"),
                new Boot("Boot EU 43", 43, 14m, "boot9"),
                new Boot("Boot EU 44", 44, 16m, "boot10"),
                new Boot("Boot EU 46", 46, 16m, "boot11")
            },

            EquipmentKind.Skis => new List<Equipment>
            {
                new Ski("Junior 135", 135, 20, 35, SkillLevel.Beginner, SkillLevel.Beginner, 10m, "ski1"),
                new Ski("Starter 145", 145, 30, 55, SkillLevel.Beginner, SkillLevel.Intermediate, 15m, "ski2"),
                new Ski("Easy Ride 155", 155, 45, 65, SkillLevel.Beginner, SkillLevel.Intermediate, 16m, "ski3"),
                new Ski("Cruiser 160", 160, 50, 70, SkillLevel.Beginner, SkillLevel.Intermediate, 18m, "ski4"),
                new Ski("Sport 170", 170, 60, 75, SkillLevel.Intermediate, SkillLevel.Advanced, 20m, "ski5"),
                new Ski("All-Mountain 175", 175, 65, 85, SkillLevel.Intermediate, SkillLevel.Advanced, 22m, "ski6"),
                new Ski("Carver 180", 180, 70, 90, SkillLevel.Intermediate, SkillLevel.Advanced, 25m, "ski7"),
                new Ski("Freeride 185", 185, 80, 100, SkillLevel.Advanced, SkillLevel.Expert, 28m, "ski8"),
                new Ski("Power 190", 190, 85, 110, SkillLevel.Beginner, SkillLevel.Intermediate, 31m, "ski9"),
                new Ski("Race 190", 190, 90, 120, SkillLevel.Expert, SkillLevel.Expert, 35m, "ski10"),
            },

            EquipmentKind.Poles => new List<Equipment>
            {
                new Pole("Pole 90", 90,5m, "pole1"),
                new Pole("Pole 95", 95,5m, "pole2"),
                new Pole("Pole 100", 100,6m, "pole3"),
                new Pole("Pole 105", 105, 6m, "pole4"),
                new Pole("Pole 110", 110, 6m, "pole5"),
                new Pole("Pole 115", 115, 6m, "pole6"),
                new Pole("Pole 120", 120, 7m, "pole7"),
                new Pole("Pole 125", 125, 7m, "pole8"),
                new Pole("Pole 130", 140, 7m, "pole9"),
                new Pole("Pole 140", 140, 8m, "pole10"),
            },
        };

        foreach (Equipment item in items)
        {
            item.UpdateMatch(skier);
        }

        return items.OrderByDescending(i => i.MatchPercent).ToList();
    }
}
