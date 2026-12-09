using System;
using System.Collections.Generic;
using System.Text;

namespace Ass___06
{
    public class DeliveryReport
    {
        public void PrintTrackingStatus(ITrackable shipment)
        {
            if (shipment != null)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }
        }

        public void PrintInsurance(IInsurable shipment)
        {
            if (shipment != null)
            {
                Console.WriteLine(shipment.CalculateInsurance());
            }
        }

    }
}
