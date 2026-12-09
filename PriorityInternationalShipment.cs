namespace Ass___06
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal fee, DeliveryAddress deliveryAddress, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, fee, deliveryAddress, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"PRIORITY Customs Report [{TrackingCode}] -> {DestinationCountry}, Fast-track clearance");
        }

    }
}
