using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment1OOP
{
    internal abstract partial class Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;

        static int TotalShipmentsCreated;
        partial void OnTrackingStatusChanged(string newStatus);

        private DeliveryAddress destination;

        static Shipment()
        {
            Console.WriteLine("Shipment System Initialized");
            TotalShipmentsCreated = 0;
        }

        public Shipment()
        {
            TotalShipmentsCreated++;
            trackingCode = "Unknown";
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            destination = new DeliveryAddress("sohag", "15th", 123);
        }

        public Shipment(string trackingCode)
        {
            TotalShipmentsCreated++;

            this.trackingCode = trackingCode;
            description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;
            destination = new DeliveryAddress("sohag","15th",123);
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee,string city,string street,int buildingNum)
        {
            TotalShipmentsCreated++;

            this.trackingCode = trackingCode;
            this.description = description;
            this.weight = weight;
            this.deliveryFee = deliveryFee;
            destination = new DeliveryAddress(city,street,buildingNum);
        }

        public DeliveryAddress Destination
        {
            get { return destination; }
            
        }

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        public void UpdateWeight(double newWeight)
        {
            if (newWeight > 0)
            {
                weight = newWeight;
            }
        }

        public void UpdateWeight(double newWeight,double extraWeight)
        {
            if (newWeight > 0 && extraWeight > 0)
            {
                weight = newWeight + extraWeight;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        public decimal UpdateDeliveryFee
        {
            get { return deliveryFee; }
            set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }


        public virtual void PrintShipment()
        {
            Console.WriteLine($"tracking code : {TrackingCode}");
            Console.WriteLine($"description : {Description}");
            Console.WriteLine($"weight : {Weight}");
            Console.WriteLine($"deliveryFee : {DeliveryFee}");
            Console.WriteLine($"estimatedCost : {EstimatedCost}");
        }


        public abstract decimal EstimatedCost { get; }

        public abstract void AbstractedPrintShipment();


        public abstract Shipment CopyShipment();

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment shipment = (Shipment)MemberwiseClone();
            shipment.destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);

            return shipment;
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }


        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }


    }

}
