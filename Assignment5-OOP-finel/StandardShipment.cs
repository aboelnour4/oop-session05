using System;

namespace Assignment5_OOP_finel
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            UpdateTrackingStatus("In Transit");
        }

        public override string ShipmentType
        {
            get { return "Standard"; }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5m); }
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("===== Standard Shipment =====");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine(GetTrackingStatus());
        }
    }
}