using Assignment3OOP;
using Assignment4OOP;
using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Assignment1OOP
{
    internal class DeliveryCenter
    {
        public Driver Driver { get; set; }
        private Shipment[] shipments;
        private string centerName;


        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }

        public string CenterName
        {
            get
            {
                return centerName;
            }
            set
            {
                if (!string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
                {
                    centerName = value;
                }
            }
        }


        public Shipment this[int index]
        {
            
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];
                else
                    return default;
            }
            set
            {

                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if(!string.IsNullOrEmpty(trackingCode) && !string.IsNullOrWhiteSpace(trackingCode))
                {
                   
                    for (int i = 0; i < shipments.Length; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                        {
                            return shipments[i];
                        }
                    }
                }


                return default;
            }
        }


        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    Console.WriteLine("Shipment added successfully.");
                    shipments[i] = shipment;
                    Console.WriteLine("-------------------------------");
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(Shipment shipment , string trackingCode)
        {
            if (shipment == null || string.IsNullOrEmpty(trackingCode) || string.IsNullOrWhiteSpace(trackingCode))
            {
                return false;
            }
            else
            {
                if (shipments.Length >= 0)
                {


                    for (int i = 0; i < shipments.Length; i++)
                    {
                        if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                        {
                            Console.WriteLine("Shipment removed successfully.");

                            shipments[i] = null;
                            return true;
                        }
                    }
                }
                return false;
            }

           
        }

        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine($"Tracking Code: {shipments[i].TrackingCode} - Status: {((ITrackable)shipments[i]).GetTrackingStatus()}");
                }
            }
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                    Console.WriteLine("-------------------------------");
                }
            }
        }
    }
}
