using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class ExpressShipment :Shipment ,ITrackable,IInsurable
    {
            
            
        private decimal extraFee;
        public ExpressShipment(string trackingCode, string description, double weight,
        decimal deliveryFee, DeliveryAddress destination, decimal extrafee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            extraFee = extrafee;

        }
        public decimal extrafee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }
        public override double EstimatedCost
        {
            get
            {
                return (double)DeliveryFee + ((double)Weight * 5) + (double)extraFee;


            }

        }
        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"DeliveryFee {DeliveryFee} ,Weight {Weight},Description {Description} ,EstimatedCost {EstimatedCost},TrackingCode {TrackingCode}, extra fee:{extraFee}");

        }
        public string GetTrackingStatus()
       => $" shipment :{trackingCode}: is ready.";
        public decimal CalculateInsurance()
        {
            return (decimal)(EstimatedCost) * 0.08m;
        }


    }
}

   
