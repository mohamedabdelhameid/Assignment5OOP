using Assignment2OOP;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3OOP
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        
        public PriorityInternationalShipment(string TrackingCode, string Description, double Weight, decimal DeliveryFee, string destinationCountry, decimal customsFee, string city, string street, int buildingNum) 
            : base(TrackingCode, Description, Weight, DeliveryFee, destinationCountry, customsFee, city, street, buildingNum)
        {
        }
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority International Shipment Customs Report generated.");
        }


    }
}
