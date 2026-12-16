using C50_GSat_OOP01;
using System.ComponentModel;
using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static void Main(string[] args)
    {
        #region Part1

        #region Question1
        //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?

        // solution => DeliveryAddress is a struct,its value type when copied to another variable we taked a seperated copy,
        // when modifying the copied variable does not affect the original variable

        // b) What happens when a Customer variable is copied into another variable and one variable modifies the object

        // solution => Customer is a class,it is a Reference Type. When a variable is copied, both variables refer to the same object in memory.

        // modifying the object through one variable affects the object accessed by the other variable.
        #endregion

        #region Question2
        // a) Identify at least three problems with this design from an encapsulation perspective.

        // solution => 
        // 1. Public Fields: All fields are public, any part of the program can access and modify directly
        // 2. No Data Validation: The design allows invalid values, such as negative Weight or DeliveryFee
        // 3. Poor Maintainability: Changing the internal implementation may affect other parts of the program 

        // b) How can private fields and public properties improve this design?

        // solution =>
        //1.  Making fields private 
        //2.  Using public properties or getter and setter to control access to data
        //3.  Adding validation inside property setter to prevent invalid values

        #endregion

        #endregion

        #region Part2

        #region Question1

        //Console.Write("Enter City: ");
        //string city = Console.ReadLine()!;

        //Console.Write("Enter Street: ");
        //string street = Console.ReadLine()!;

        //Console.Write("Enter Building Number: ");
        //int buildingNumber = int.Parse(Console.ReadLine()!);

        //DeliveryAddress deliveryAddress1 = new DeliveryAddress(city,street,buildingNumber);

        //DeliveryAddress deliveryAddress2 = new DeliveryAddress();

        //deliveryAddress2 = deliveryAddress1;

        //deliveryAddress2.Street = "Abass Elakaad";
        //deliveryAddress2.BuildingNumber = 14;

        //deliveryAddress1.GetFullAddress();
        //deliveryAddress2.GetFullAddress();


        #endregion

        #region Question2(Ceate a Shipment struct)

        //Shipment sh1 = new Shipment
        //{
        //    TrackingCode = "sh101",
        //    Description = "electrical Tools",
        //    Weight = 3,
        //};
        //Shipment sh2 = new Shipment
        //{
        //    TrackingCode ="sh102" ,
        //    Description = "Sport Tools",
        //    Weight = 5,
        //};

        //sh1.PrintShipment();
        //Console.WriteLine("==========================================================");
        //sh2.PrintShipment();
        #endregion

        #region Question3(Ceate a DeliveryCenter struct)

        DeliveryCenter center1 = new DeliveryCenter(3);


        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"enter shipment {i + 1} data");

            Console.Write("tracking code:");
            string trackingCode = Console.ReadLine()!;

            Console.Write("description:");
            string description = Console.ReadLine()!;

            Console.Write("weight:");
            double weight = double.Parse(Console.ReadLine()!);

            Console.Write("deliveryfee:");
            decimal deliveryFee = decimal.Parse(Console.ReadLine()!);

            Console.Write("city:");
            string city = Console.ReadLine()!;

            Console.Write("Street:");
            string street = Console.ReadLine()!;

            Console.Write("Building Number:");
            int buildingNumber = int.Parse(Console.ReadLine()!);

            DeliveryAddress address = new DeliveryAddress( city, street, buildingNumber );

            Shipment shipment = new Shipment( trackingCode,description,weight,deliveryFee,address);

            bool added = center1.AddShipment(shipment);

            Console.WriteLine(added ? "Shipment Added Successfully" : "Delivery Center is Full");
            Console.WriteLine("================================================================");

        }


        Console.WriteLine("All Shipments:");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Shipment {i + 1}:");
            center1[i].PrintShipment();
            Console.WriteLine("======================================");
        }


        Console.Write("enter tracking code: ");
        string searchCode = Console.ReadLine()!;


        Shipment foundShipment = center1[searchCode];


        if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
        {
            foundShipment.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }


        Console.WriteLine("DeliveryAddress Copy Demonstration:");

        DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Nasr City", 10);

        DeliveryAddress copiedAddress = originalAddress;

        copiedAddress.City = "Alexandria";

        originalAddress.GetFullAddress();
        copiedAddress.GetFullAddress();
        #endregion

        #endregion

    }
}