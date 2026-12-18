using Assignment1OOP;
using Assignment2OOP;
using System.Reflection.Metadata;

namespace Assignment5OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Part 1
            //a) What is a static field, and how is it different from an instance field ?
            //b) What is a static method? Can a static method directly access instance members?
            //c) What is a static constructor, and when is it executed ?
            //d) What is a static class? Can you create an object from a static class?

            // Part 1
            // Q1 - A => both variable refer to the same object in memory.
            // Q1 - B => No, copies an exiting object reference.
            // Q1 - c => Copying an object creates a new object in memory, while copying reference means both variables refer to the same object in memory.

            // Q2 - A => shallow copy creates a new object in memory and copies the values of the value type fields.
            // Q2 - B => deep copy creates a new object and recursively copies all nested object.
            // Q2 - C => Shallow copy copies the reference of the reference-type members both objects refer to the same instance.
            // Q2 - D => Deep copy creates a new instance of each reference-type member and copies their values.
            // Q2 - E => we have a nested object and we want to change it without affecting the original object.

            // Q3 - A => static field is a variable that belongs to the class not to any instance.
            // Q3 - B => static method is a method that belongs to the class not to any instance. No, a static method cannot directly access instance members.
            // Q3 - C => static constructor is a constructor that belongs to the class not to any instance. It is executed first time the class is accessed.
            // Q3 - D => static class is a class that can only contain static members. No, you cannot create an object from a static class.

            // Q4 - A => EX. method is a method let you add new methds to exiting types without modifying the original type
            // Q4 - B => static keyword
            // Q4 - C => in static class
            // Q4 - D => no , not directly 

            // Q5 - A => partial class allows you to split it into multiple files
            // Q5 - B => to share it with another developer if you want 
            // Q5 - C => partial method allow you to split it (signeture , body) and share it with another developer to code it
            // Q5 - D => compiler removes its declaration

            // Part 2
            Shipment sh1 = new StandardShipment("sh001", "Labtop" , 14.3 , 15.0m,"sohag","15th",123);
            Shipment sh2 = sh1;

            Console.WriteLine(sh1.Description);
            Console.WriteLine(sh2.Description);
            Console.WriteLine(ReferenceEquals(sh1,sh2));

            sh2.Description = "TV";
            Console.WriteLine("========After Changing==========");
            Console.WriteLine(sh1.Description);
            Console.WriteLine(sh2.Description);

            sh2 = sh1.ShallowCopy();
            sh2.Description = "TV";
            Console.WriteLine("========After Shallow copy==========");
            Console.WriteLine(sh1.Description);
            Console.WriteLine(sh2.Description);
            Console.WriteLine(ReferenceEquals(sh1, sh2));
            Console.WriteLine("========After Change city copy==========");
            Console.WriteLine(sh1.Destination.City);
            sh2.Destination.City = "Cairo";
            Console.WriteLine(ReferenceEquals(sh1.Destination, sh2.Destination));
            Console.WriteLine(sh1.Destination.City);
            Console.WriteLine(sh2.Destination.City);


            sh2 = sh1.DeepCopy();
            sh2.Description = "TV";
            Console.WriteLine("========After Deep copy==========");
            Console.WriteLine(sh1.Description);
            Console.WriteLine(sh2.Description);
            Console.WriteLine(ReferenceEquals(sh1, sh2));
            Console.WriteLine("========After Change city copy==========");
            Console.WriteLine(sh1.Destination.City);
            sh2.Destination.City = "Alex";
            Console.WriteLine(ReferenceEquals(sh1.Destination, sh2.Destination));
            Console.WriteLine(sh1.Destination.City);
            Console.WriteLine(sh2.Destination.City);



            
            Console.WriteLine($"Total : {Shipment.GetTotalShipmentsCreated()}");


            Shipment sh3 = new StandardShipment("Sh005", "Mobile", 0.572, 35.0m , "Sohag" , "elniel",111);
            Console.WriteLine($"Total : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();

            InternationalShipment ins = new InternationalShipment("ins01", "NoThing", 14.0, 125.2m, "Germany", 122.0m, "munich", "unKnown", 1111);

            ins.TrackingStatus = "Out For Delivery";
            
            Console.WriteLine(ins.GetSummary());

            ins.UpdateTrackingStatus("Delivered");

            Console.WriteLine(ins.IsDelivered());
        }
    }
}
