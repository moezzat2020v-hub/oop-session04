using System;
using System.Collections.Generic;
using System.Text;

namespace Ass___06
{
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override void PrintShipment()
         {
            base.PrintShipment();
         }

}
}
