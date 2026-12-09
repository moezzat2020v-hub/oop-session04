using System;
using System.Collections.Generic;
using System.Text;

namespace Ass___06
{
    public class StandardShipment : Shipment , ITrackable , IInsurable
    {
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.5m;
        }
        public string GetTrackingStatus()
        {
            return $"Standard Shipment [{TrackingCode}] is in Ready.";
        }
    
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m);
        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination}");

        }
        
           
    }
}
