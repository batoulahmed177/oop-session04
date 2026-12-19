   namespace oop_session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question1 
            //Q1 Abstraction
            //a) What is Abstraction in Object - Oriented Programming?
            //sol:
            //is the process of hiding unnecessary implementation details and showing only the essential features of an obj
            //b) Why is abstraction considered one of the four pillars of OOP ?
            //sol:
            //it reduces complexity, hides implementation , it supports maintainability
            #endregion
            #region question2
            //            Q2 Abstract Classes vs. Interfaces
            //a) What is the difference between an Abstract Class and an Interface?
            //sol:
            //abstract it's like a normal class ,it support concrete and abstruct methods, i cannot take an instance from it
            //can have ctor, firlds, para..   , a class can inherit one abstract class , it use override keyword in derived class
            //interface: can take an instance from it ,cannot have ctors or fields, a class can implement multiple interfaces
            //support public access modifiers only 
            //b) When would you choose an Interface instead of an Abstract Class?
            //when i neend only to define a signature of a methods and doesnot need a ctors or fields
            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //no just one abstruct class because it doesnot support multiple iheritance , yes a class can imple.. multiple interfaces
            #endregion
            #region question3
            //            8 Main() Checklist
            //☐ a.Create one StandardShipment. >>
            //☐ b.Create one ExpressShipment.>>
            //☐ c.Create one InternationalShipment.>>

            //☐ d.Add all shipments to the DeliveryCenter.>>
            //☐ e.Print all shipment details.>>
            //☐ f.Print the tracking status of every shipment.>>
            //☐ g.Print the insurance cost of every shipment.>>

            //☐ h.Store the shipment objects in an ITrackable[] array and print their tracking statuses.
            //☐ i.Store the shipment objects in an IInsurable[] array and print their insurance values.

            StandardShipment standardShip = new StandardShipment("laptop", "SH001", 3, 80,
                new DeliveryAddress("cairo", "tahrir street", 157));
            ExpressShipment expressShip = new ExpressShipment("SH002", "Mopile phone", 2, 60, new DeliveryAddress("alex", "montazah", 2), 35);

            InternationalShipment interShip = new InternationalShipment("SH003", "television", 8, 120, new DeliveryAddress("munich", "maxvorstadt", 22), "Germany", 100);
            DeliveryCenter deliveryCenter = new DeliveryCenter("Delivery Center");
           
            deliveryCenter.AddShipment(standardShip);
            deliveryCenter.AddShipment(expressShip);
            deliveryCenter.AddShipment(interShip);
            deliveryCenter.PrintAllShipments();
            deliveryCenter.PrintcalculateInsurance();
            deliveryCenter.PrintTrackingStatuses();
            IInsurable [] i =
            {
                standardShip,
                expressShip,
            interShip

            };
            foreach(IInsurable I in i)
            {
                Console.WriteLine(  I.CalculateInsurance());
                Console.WriteLine();
            }
            ITrackable[] t =
           {
                standardShip,
                expressShip,
            interShip

            };
            foreach (ITrackable T in t)
            {
                Console.WriteLine(T.GetTrackingStatus());
                Console.WriteLine();
            }

            #endregion

        }
    }
}
