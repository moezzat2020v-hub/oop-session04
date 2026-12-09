using System;
using System.Collections.Generic;
using System.Text;

namespace Ass___06
{
    public class InternationalShipment : Shipment , ITrackable , IInsurable
    {
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.8m;
        }
    
        public string GetTrackingStatus()
        {
            return $"International Shipment [{TrackingCode}] is in Ready.";
        }
        private string _DestinationCountry;
        private decimal _CustomsFee;
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _DestinationCountry = destinationCountry;
            _CustomsFee = customsFee;
        }

        public string DestinationCountry
        {
            get
            {
                return _DestinationCountry;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _DestinationCountry = value;
                }
            }

        }

        public decimal CustomsFee
        {
            get
            {
                return _CustomsFee;
            }
            set
            {
                if (value >= 0)
                {
                    _CustomsFee = value;
                }
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + CustomsFee;

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report [{TrackingCode}] -> {DestinationCountry}, Customs Fee: {CustomsFee} EGP");
        }


        public override string ToString()
        {
            return $"International Shipment: {TrackingCode}, {Description}, Weight: {Weight} kg, Delivery Fee: ${DeliveryFee}, Customs Fee: ${CustomsFee}, Estimated Cost: ${EstimatedCost}, Destination: {Destination}, Destination Country: {DestinationCountry}";
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Destination: {Destination}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
        }
    }
}
