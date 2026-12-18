using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace Assignment1OOP
{
    internal partial class Shipment
    {
        //- Tracking Status.
        //- GetTrackingStatus().
        //- UpdateTrackingStatus().
        public string TrackingStatus { get; set; }
        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }

        public void UpdateTrackingStatus(string newTrackingStatus)
        {
            TrackingStatus = newTrackingStatus;
            OnTrackingStatusChanged(newTrackingStatus);
        }



    }
}
