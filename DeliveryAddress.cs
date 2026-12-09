using System;
using System.Collections.Generic;
using System.Text;

namespace Ass___06
{
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.City = city;
            this.Street = street;
            this.BuildingNumber = buildingNumber;

        }

        public void GetFullAddress()
        {
            Console.WriteLine($"City: {City}, Street: {Street}, Building Number: {BuildingNumber}");
        }
    }
}
