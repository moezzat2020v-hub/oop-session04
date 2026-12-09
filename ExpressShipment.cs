using System;
using System.Collections.Generic;
using System.Text;

namespace Ass___06
{
    public class ExpressShipment : Shipment , ITrackable , IInsurable
    {
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.8m;
        }
        public string GetTrackingStatus()
        {
            return $"ExpressA Shipment [{TrackingCode}] is in Ready.";
        }
        private decimal _ExtraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _ExtraFee = extraFee;
        }

        public decimal ExtraFee
        {
            get { return _ExtraFee; }

            set { if (value >= 0) _ExtraFee = value; }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + ExtraFee;

        public override string ToString()
        {
            return $"Express Shipment: {TrackingCode}, {Description}, Weight: {Weight} kg, Delivery Fee: ${DeliveryFee}, Extra Fee: ${ExtraFee}, Estimated Cost: ${EstimatedCost}, Destination: {Destination}";
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Extra Fee: {ExtraFee}");
            Console.WriteLine($"Destination: {Destination}");
        }
    }
    
}
