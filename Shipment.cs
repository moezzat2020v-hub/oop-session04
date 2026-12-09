using System;
using System.Collections.Generic;
using System.Text;

namespace Ass___06
{
    public abstract class Shipment
    {
        public string _TrackingCode;
        private string _Description;
        private decimal _Weight;
        private decimal _DeliveryFee;

        //public Shipment(string trackingCode)
        //{
        //    _TrackingCode = trackingCode;
        //    _Description = "unkown";
        //    _Weight = 1;
        //    _DeliveryFee = 50;
        //    Destination = default;
        //}


        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            _TrackingCode = trackingCode;
            _Description = description;
            _Weight = weight;
            _DeliveryFee = deliveryFee;
            Destination = destination;
        }



        public string TrackingCode 
        {
            get
            {
                return _TrackingCode;
            }
           private set
            {
               if (!string.IsNullOrWhiteSpace(value))
                {
                    _TrackingCode = value;
                }
            }
        }

        public string Description 
        { 
            get
            {
                return _Description;
            }   
            set
            { 
             if(string.IsNullOrWhiteSpace(value))
                {
                    _Description = value;
                }
            }
        }

        public decimal Weight
        {
            get
            {
                return _Weight;
            }
            set
            {
             if(value > 0)
                {
                    _Weight = value;
                }
            }
        }

    

         public decimal DeliveryFee
        {
            get
            {
                return _DeliveryFee;
            }
            private set
            {
                if (value > 0)
                {
                    _DeliveryFee = value;
                }
            }
        }



        public abstract decimal EstimatedCost { get; }



        public DeliveryAddress Destination { get; set; }

        

        public void UpdateDeliveryFee(decimal newFee)
          {
              if (newFee > 0)
            {
                DeliveryFee = newFee;
            }   
          }

        public abstract void PrintShipment();

        public void updateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
            }
        }

        public void updateWeight(decimal newWeight, decimal packingWeight)
         {

         }

    }
}
