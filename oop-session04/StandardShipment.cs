using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class 
            StandardShipment : Shipment ,ITrackable ,IInsurable
    {
        public StandardShipment(string trackingCode, string description, double weight,
       decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }
       public string GetTrackingStatus()
        => $" shipment :{trackingCode}: is ready.";
        public decimal CalculateInsurance()
        {
            return (decimal)(EstimatedCost) * 0.05m ;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("----StandardShipment--------\n ");
            Console.WriteLine($"DeliveryFee {DeliveryFee} ,Weight {Weight},Description {Description} ,TrackingCode {TrackingCode}");
        }
        public override double EstimatedCost
        {
            get
            {
                return (double)DeliveryFee + Weight * (double)5;
            }
        }



    }
}
