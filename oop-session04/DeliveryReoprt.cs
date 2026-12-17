using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine(
                "Insurance Cost: " +
                shipment.CalculateInsurance() + " EGP");
        }

    }
}
