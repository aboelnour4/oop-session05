using System;

namespace Assignment5_OOP_finel
{
    public class DeliveryCenter
    {
        private Shipment[] shipments;

        public string CenterName { get; set; }
        public Driver Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment shipment in shipments)
                {
                    if (shipment != null &&
                        shipment.TrackingCode == trackingCode)
                        return shipment;
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            DeliveryUtilities.PrintSystemTitle();

            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    DeliveryUtilities.PrintSeparator();
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            DeliveryUtilities.PrintSeparator();

            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                    Console.WriteLine(shipment.GetTrackingStatus());
            }
        }

        public void PrintAllInsuranceCosts()
        {
            DeliveryUtilities.PrintSeparator();

            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                    DeliveryReport.PrintInsurance(shipment);
            }
        }
    }
}