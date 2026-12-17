namespace Assignment5_OOP_finel
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region part2

           

            Console.WriteLine("Smart Delivery Management System");

            Console.WriteLine("Creating Shipments");

            DeliveryAddress address1 =
                new DeliveryAddress("Cairo", "Nasr City", 10);

            DeliveryAddress address2 =
                new DeliveryAddress("Giza", "October", 20);

            DeliveryAddress address3 =
                new DeliveryAddress("Alexandria", "Miami", 30);

            StandardShipment shipment1 =
                new StandardShipment("SH001", "Books", 3m, 50m, address1);

            ExpressShipment shipment2 =
                new ExpressShipment("SH002", "Laptop", 2m, 60m, address2, 25m);

            InternationalShipment shipment3 =
                new InternationalShipment("SH003", "Mobile", 8m, 70m,
                    address3, "Germany", 30m);

            Console.WriteLine("\nStandard Shipment Created");
            Console.WriteLine("Express Shipment Created");
            Console.WriteLine("International Shipment Created");

            Console.WriteLine("\nTotal Shipments Created : " +
                Shipment.GetTotalShipmentsCreated());

            Console.WriteLine("Object Copying");

            Shipment assignedShipment = shipment1;

            Console.WriteLine("  Original Shipment  : " + shipment1.TrackingCode);
            Console.WriteLine("Assigned Shipment  : " + assignedShipment.TrackingCode);

            Console.WriteLine(" Same Object : " +
                ReferenceEquals(shipment1, assignedShipment));

            Console.WriteLine("  Shallow Copy");

            Shipment shallowCopy = shipment1.ShallowCopy();

            Console.WriteLine("Original Shipment Address : " +
                shipment1.Destination.City);

            Console.WriteLine("Copied Shipment Address   : " +
                shallowCopy.Destination.City);

            Console.WriteLine(" Changing copied shipment address...");

            shallowCopy.Destination.City = "Giza";

            Console.WriteLine(" Original Shipment Address : " +
                shipment1.Destination.City);

            Console.WriteLine("Copied Shipment Address   : " +
                shallowCopy.Destination.City);

            Console.WriteLine(" Same DeliveryAddress Object : " +
                ReferenceEquals(shipment1.Destination, shallowCopy.Destination));

            Console.WriteLine("  Deep Copy");

            shipment1.Destination.City = "Cairo";

            Shipment deepCopy = shipment1.DeepCopy();

            Console.WriteLine("Original Shipment Address : " +
                shipment1.Destination.City);

            Console.WriteLine("Copied Shipment Address   : " +
                deepCopy.Destination.City);

            Console.WriteLine("  Changing copied shipment address...");

            deepCopy.Destination.City = "Giza";

            Console.WriteLine(" Original Shipment Address : " +
                shipment1.Destination.City);

            Console.WriteLine(" Copied Shipment Address   : " +
                deepCopy.Destination.City);

            Console.WriteLine("  Same DeliveryAddress Object : " +
                ReferenceEquals(shipment1.Destination, deepCopy.Destination));

            
            Console.WriteLine("Extension Methods");

            Console.WriteLine(shipment1.GetSummary());
            Console.WriteLine(shipment2.GetSummary());
            Console.WriteLine(shipment3.GetSummary());

            Console.WriteLine(" SH001 Is Delivered : " + shipment1.IsDelivered());
            Console.WriteLine("SH003 Is Delivered : " + shipment3.IsDelivered());

            Console.WriteLine("Tracking Status");

            shipment2.UpdateTrackingStatus("Out For Delivery");

            Console.WriteLine("Static Utilities");

            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();

            Console.WriteLine("  Total Shipments Created : " +
                Shipment.GetTotalShipmentsCreated());

            Console.WriteLine("Partial Method");

            shipment3.UpdateTrackingStatus("Delivered");

            DeliveryCenter center = new DeliveryCenter("Main Delivery Center");

            center.AddShipment(shipment1);
            center.AddShipment(shipment2);
            center.AddShipment(shipment3);

            center.PrintAllShipments();
            center.PrintTrackingStatuses();
            center.PrintAllInsuranceCosts();


            Console.ReadKey();




            #endregion





















        }
    }
}
