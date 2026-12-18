using Assignment1OOP;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3OOP
{
    internal static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment != null)
            {
                shipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment is null.");
            }
        }
    }
}
