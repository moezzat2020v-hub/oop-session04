namespace Ass___06
{
    public class DeliveryCenter
    {
        private Shipment[] _shipments;

        public string CenterName { get; set; } = "Unknown";
        public Driver Driver { get; set; }

        public DeliveryCenter()
        {
            _shipments = new Shipment[20];
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                    return _shipments[index];
                return null;
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (var shipment in _shipments)
                {
                    if (shipment != null && shipment.TrackingCode == trackingCode)
                        return shipment;
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine();


            foreach (var shipment in _shipments)
            {
                if (shipment != null)
                {
                    Console.WriteLine();
                    Console.WriteLine("------------------------------------------");
                    Console.WriteLine();
                    shipment.PrintShipment();
                }
            }


            Console.WriteLine();
            Console.WriteLine("==========================================");

        }

            public void PrintTrackingStatuses()
        {
            if (_shipments == null)
            {
                return;
            }

            foreach (var shipment in _shipments)
            {
                if (shipment is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }
        public void PrintInsurances()
        {
            if (_shipments == null)
            {
                return;
            }

            foreach (var shipment in _shipments)
            {
                if (shipment is IInsurable insurable)
                {
                    Console.WriteLine(insurable.CalculateInsurance());
                }
            }
        }
    }
}
