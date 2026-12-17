using System;

namespace Assignment5_OOP_finel
{
    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            if (shipment != null)
                Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment != null)
                Console.WriteLine(
                    $"Insurance Cost: {shipment.CalculateInsurance()}"
                );
        }
    }
}