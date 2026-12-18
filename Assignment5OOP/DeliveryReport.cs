using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment4OOP
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable Shipment) {
            Console.WriteLine($"Shipment Status: {Shipment.GetTrackingStatus()}");
        }

        public void PrintInsurance(IInsurable Shipment)
        {
            Console.WriteLine($"Insurance Cost: {Shipment.CalculateInsurance()}");
        }
    }
}
