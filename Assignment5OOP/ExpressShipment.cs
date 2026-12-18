using Assignment1OOP;
using Assignment4OOP;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2OOP
{
    internal class ExpressShipment : Shipment, /**ITrackable, */IInsurable
    {
        
        private decimal extraFee;

        public ExpressShipment(string TrackingCode, string Description, double Weight, decimal DeliveryFee, decimal ExtraFee, string City , string Street , int BuildingNumber) : base(TrackingCode, Description, Weight, DeliveryFee, City, Street, BuildingNumber)
        {
            this.ExtraFee = ExtraFee;
        }

        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }
            set
            {
                if (value > 0)
                {
                    extraFee = value;
                }
                else
                {
                    Console.WriteLine("Fee must be a positive value.");
                }
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return (DeliveryFee + (decimal)(Weight * 5) + ExtraFee);
            }
        }

         


        public override void AbstractedPrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"extraFee : {ExtraFee}");

        }

        //public override string GetTrackingStatus()
        //{
        //    return "Shipment is Out for Delivery.";
        //}

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        public override Shipment CopyShipment()
        {
            return new StandardShipment(TrackingCode, Description, Weight, DeliveryFee, Destination.City, Destination.Street, Destination.BuildingNumber);
        }

    }
}
