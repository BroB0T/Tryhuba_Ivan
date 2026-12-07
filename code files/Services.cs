using System.Globalization;

namespace SkiResort;

public static class RoomAllocator
{
    public static int ToRoomNumber(int floor, int roomIndex)
    {
        return floor * 100 + roomIndex;
    }
}

public static class Pricing
{
    public static List<ReceiptLine> BuildReceipt(Order order)
    {
        List<ReceiptLine> receiptLines = new List<ReceiptLine>();

        if (order.Mode == OrderMode.FullSet)
        {
            //equipment
            foreach (Equipment equipment in order.SelectedEquipment.Values)
            {
                decimal equipmentPrice = equipment.PricePerDay * order.Days;
                string equipmentDescription = equipment.Name + " x " + order.Days + " day(s)";

                ReceiptLine equipmentLine = new ReceiptLine(equipmentDescription, equipmentPrice);
                receiptLines.Add(equipmentLine);
            }

            //room
            decimal roomPricePerNight = order.Room.Type.PricePerNight;
            decimal totalRoomPrice = roomPricePerNight * order.Days;

            string roomDescription = "Room " + order.Room.Number + " | " + order.Room.Type + " x " + order.Days + " night(s)";

            ReceiptLine roomLine = new ReceiptLine(roomDescription, totalRoomPrice);

            receiptLines.Add(roomLine);

            //service
            foreach (ExtraService service in order.Services)
            {
                decimal servicePrice = service.Cost(order.Days);
                string serviceDescription;

                if (service.PerNight)
                {
                    serviceDescription = service.Name + " x " + order.Days + " night(s)";
                }
                else
                {
                    serviceDescription = service.Name;
                }

                ReceiptLine serviceLine = new ReceiptLine(serviceDescription, servicePrice);

                receiptLines.Add(serviceLine);
            }
        }

        //pass
        decimal totalPassPrice = Catalog.PassPricePerDay * order.Days;

        string passDescription = "Ski pass x " + order.Days + " day(s)";

        ReceiptLine passLine = new ReceiptLine(passDescription, totalPassPrice);

        receiptLines.Add(passLine);

        return receiptLines;
    }


    // sum
    public static decimal Total(IEnumerable<ReceiptLine> receiptLines)
    {
        decimal totalAmount = 0;

        foreach (ReceiptLine receiptLine in receiptLines)
        {
            totalAmount = totalAmount + receiptLine.Amount;
        }

        return totalAmount;
    }

    public static string Money(decimal amount)
    {
        string formattedAmount = amount.ToString("C2", CultureInfo.GetCultureInfo("en-US"));

        return formattedAmount;
    }

    public static string FormatLine(string description, string amount, int width)
    {
        int availableSpace = width - amount.Length - 1;

        if (availableSpace < 0)
        {
            availableSpace = 0;
        }

        if (description.Length > availableSpace)
        {
            if (availableSpace <= 2)
            {
                description = description.Substring(0, availableSpace);
            }
            else
            {
                description = description.Substring(0, availableSpace - 2) + "..";
            }
        }

        string formattedDescription = description.PadRight(availableSpace + 1);

        string formattedLine = formattedDescription + amount;

        return formattedLine;
    }
}

public static class PaymentService
{
    public static bool TryPay(decimal amount)
    {
        if (amount > 0)
        {
            return true;
        }

        return false;
    }
}
