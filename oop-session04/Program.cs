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
            #region ques3
            // 1. Create Driver
            Driver driver = new Driver(
                1, 01012345678, "Ahmed Mohamed"
            );

            // 2. Create DeliveryCenter
            DeliveryCenter center = new DeliveryCenter("Cairo Center");

            // 3. Assign Driver
            center.driver = driver;

            // 4. Create DeliveryAddress
            DeliveryAddress address1 =
                new DeliveryAddress("Cairo", "Street 1", 155 );

            DeliveryAddress address2 =
                new DeliveryAddress("Cairo", "Street 2", 22);

            DeliveryAddress address3 =
                 new DeliveryAddress("Cairo", "Street 3", 3);

            // 5. Create StandardShipment
            StandardShipment standard = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                address1
            );

            // 6. Create ExpressShipment
            ExpressShipment express = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60,
                address2,
                30
            );

            // 7. Create InternationalShipment
            InternationalShipment international =
                new InternationalShipment(
                    "SH003",
                    "Television",
                    8,
                    120,
                    address3,
                    "Germany",
                    100
                );

            // 8. Add Shipments
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // 9. Print All Shipments
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            Console.WriteLine("Driver: " + center.driver.FullName);

            center.PrintAllShipments();

            // 10. Print Tracking Statuses
            Console.WriteLine("\n==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");

            center.PrintTrackingStatuses();

            // 11. Delivery Report
            DeliveryReport report = new DeliveryReport();

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("==========================================");

            report.PrintInsurance(standard);
            report.PrintInsurance(express);
            report.PrintInsurance(international);

            // 12. ITrackable Array
            Console.WriteLine("\n==========================================");
            Console.WriteLine("ITrackable Array");
            Console.WriteLine("==========================================");

            ITrackable[] trackables =
            {
            standard,
            express,
            international
        };
            #endregion

        }
    }
}
