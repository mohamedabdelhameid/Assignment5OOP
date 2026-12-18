using Assignment1OOP;
using Assignment4OOP;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2OOP
{
    internal class StandardShipment : Shipment, /**ITrackable,*/ IInsurable
    {

        

        public StandardShipment(string TrackingCode , string Description, double Weight, decimal DeliveryFee, string city, string street, int buildingNum) : base(TrackingCode, Description, Weight, DeliveryFee, city, street, buildingNum)
        {

        }

        public override decimal EstimatedCost
        {
            get
            {
                return (DeliveryFee + (decimal)(Weight * 5));
            }
        }
        
        public override void AbstractedPrintShipment()
        {
            base.PrintShipment();
        }

        //public override string GetTrackingStatus()
        //{
        //    return "Shipment is Ready.";
        //}

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public override Shipment CopyShipment()
        {
            return new StandardShipment(TrackingCode, Description, Weight, DeliveryFee,Destination.City , Destination.Street,Destination.BuildingNumber );
        }

    }
}
