using Assignment1OOP;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment5OOP
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment s)
        {
            return $"{s.TrackingCode} | {s.GetType()} | {s.Weight} | {s.GetTrackingStatus()}";
        }

        public static bool IsDelivered(this Shipment s)
        {
            if(s.GetTrackingStatus().Contains("Delivered"))
            {
                return true;
            }
            
                
            return false;
        }
    }
}
