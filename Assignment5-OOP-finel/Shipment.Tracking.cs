using System;

namespace Assignment5_OOP_finel
{
    public abstract partial class Shipment
    {
        private string trackingStatus = "Ready";

        public string TrackingStatus
        {
            get { return trackingStatus; }
        }

        public string GetTrackingStatus()
        {
            if (trackingStatus == "Delivered")
                return $"Shipment {TrackingCode} has been Delivered.";

            return $"Shipment {TrackingCode} is {trackingStatus}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                trackingStatus = newStatus;
                OnTrackingStatusChanged(newStatus);
            }
        }

        partial void OnTrackingStatusChanged(string newStatus);

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine(
                $"Tracking status changed to: {newStatus}"
            );
        }
    }
}