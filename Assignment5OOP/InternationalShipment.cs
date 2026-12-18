using Assignment1OOP;
using Assignment4OOP;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2OOP
{
    internal class InternationalShipment : Shipment, /**ITrackable*/ IInsurable
    {

        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry { 
            get
            {
                return destinationCountry;
            }
            set
            {
                if(!string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }
        }
        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }
            set
            {
                if (value >= 0 )
                {
                    customsFee = value;
                }
            }
        }


        public override decimal EstimatedCost
        {
            get
            {
                return (DeliveryFee + (decimal)(Weight * 5) + CustomsFee);
            }
        }
        public InternationalShipment(string TrackingCode, string Description, double Weight, decimal DeliveryFee, string destinationCountry, decimal customsFee, string city, string street, int buildingNum) : base(TrackingCode, Description, Weight, DeliveryFee , city, street, buildingNum)
        {
            this.destinationCountry = destinationCountry;
            this.CustomsFee = customsFee;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report for International Shipment generated.");
        }

        public override void AbstractedPrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"destinationCountry : {DestinationCountry}");
            Console.WriteLine($"customsFee : {CustomsFee}");
        }

        //public override string GetTrackingStatus()
        //{
        //    return "Shipment is Delivered.";
        //}

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public override Shipment CopyShipment()
        {
            return new StandardShipment(TrackingCode, Description, Weight, DeliveryFee, Destination.City, Destination.Street, Destination.BuildingNumber);
        }

    }
}
