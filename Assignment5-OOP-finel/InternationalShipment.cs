using System;

namespace Assignment5_OOP_finel
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry = "Unknown";
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee >= 0 ? customsFee : 0m;

            UpdateTrackingStatus("Delivered");
        }

        public override string ShipmentType
        {
            get { return "International"; }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5m) + CustomsFee; }
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("===== Customs Report =====");
            Console.WriteLine($"Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("===== International Shipment =====");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine(GetTrackingStatus());
        }
    }
}