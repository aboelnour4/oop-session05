using System;

namespace Assignment5_OOP_finel
{
    public abstract partial class Shipment : ITrackable, IInsurable
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public static int TotalShipmentsCreated;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            this.trackingCode = string.IsNullOrWhiteSpace(trackingCode)
                ? "UNKNOWN" : trackingCode;

            this.description = string.IsNullOrWhiteSpace(description)
                ? "Unknown" : description;

            this.weight = weight > 0 ? weight : 1m;
            this.deliveryFee = deliveryFee > 0 ? deliveryFee : 50m;

            Destination = destination;

            TotalShipmentsCreated++;
        }

        public string TrackingCode
        {
            get { return trackingCode; }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public abstract decimal EstimatedCost { get; }

        public abstract void PrintShipment();

        public abstract decimal CalculateInsurance();

        public abstract string ShipmentType { get; }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }

        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        public Shipment ShallowCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();


            return copy;
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();

            copy.Destination = new DeliveryAddress(
                Destination.City,
                Destination.Street,
                Destination.BuildingNumber
            );

            TotalShipmentsCreated++;

            return copy;
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
    }
}