
using System;

namespace Ass___06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryAddress address1 = new DeliveryAddress("12 Tahrir St", "Alexandria", 6);
            DeliveryAddress address2 = new DeliveryAddress("45 Corniche Rd", "Alexandria", 7);
            DeliveryAddress address3 = new DeliveryAddress("88 Sheikh Zayed", "Alexandria", 8);

            StandardShipment standard = new StandardShipment(
                trackingCode: "SH001",
                description: "Books and stationery",
                weight: 4m,
                deliveryFee: 30m,
                destination: address1
            );

            ExpressShipment express = new ExpressShipment(
                trackingCode: "SH002",
                description: "Electronics package",
                weight: 2.5m,
                deliveryFee: 40m,
                destination: address2,
                extraFee: 25m
            );

            InternationalShipment international = new InternationalShipment(
                trackingCode: "SH003",
                description: "Medical instruments",
                weight: 6m,
                deliveryFee: 100m,
                destination: address3,
                destinationCountry: "Germany",
                customsFee: 150m
            );

            DeliveryCenter center = new DeliveryCenter
            {
                CenterName = "Main Hub"
            };

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();

            Console.WriteLine();
            Console.WriteLine("=== Tracking Statuses ===");
            center.PrintTrackingStatuses();

            Console.WriteLine();
            Console.WriteLine("=== Insurance Calculations ===");
            DeliveryReport report = new DeliveryReport();
            report.PrintInsurance(standard);
            report.PrintInsurance(express);
            report.PrintInsurance(international);

            Console.WriteLine();
            Console.WriteLine("=== Indexer Lookup (SH002) ===");
            Shipment? found = center["SH002"];
            if (found != null)
            {
                found.PrintShipment();
            }

            Console.WriteLine();
            Console.WriteLine("==========================================");
        }
    }
}