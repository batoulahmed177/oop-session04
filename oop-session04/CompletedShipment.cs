using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }
        public override double EstimatedCost
        { get {
                return (double)deliveryFee + (double )weight * 5;
            } }
        public override void PrintShipment()
        {
            Console.WriteLine($"DeliveryFee {DeliveryFee} ,Weight {Weight},Description {Description} ,EstimatedCost {EstimatedCost},TrackingCode {TrackingCode} ");

        }

    }
}
