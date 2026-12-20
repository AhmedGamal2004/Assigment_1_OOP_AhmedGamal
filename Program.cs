/*
Part 01 - Theoretical Questions
================================

Question 1: Copying a struct and a class

a) Copying a DeliveryAddress (struct):
Nothing happens to the original address. Because DeliveryAddress is a struct, it is a value type. When we assign it to another variable, C# makes a separate copy of all its field values in memory. So changing City or Street on the copy only changes that copy, and the original stays exactly the same.

b) Copying a Customer (class):
The other variable will show the new name too. Because Customer is a class, it is a reference type. Assigning one variable to another does not copy the object itself, it only copies the reference (memory address) pointing to the same object on the heap. So both variables point to the exact same Customer object, and any change made through one of them appears through the other.


Question 2: Encapsulation

a) Problems with the Shipment design:
1. No validation on the data: because all fields are public, any code outside the struct can put invalid values directly into them, like a negative or zero Weight, a negative DeliveryFee, or an empty/null Description.
2. No control over access (read/write): we cannot make a field read-only or allow changing it only through a specific method or inside the struct. Every field is open for anyone to modify freely.
3. Hard to change later (tight coupling): if other parts of the program access the public fields directly, changing how the data is stored or adding rules later (like logging, formatting, or recalculating something) could break all the code that uses Shipment.

b) How private fields and public properties improve it:
If we make the fields private and expose them using public properties (getters and setters), we control how the data is read and modified. Inside the setters, we can validate the new value before saving it (for example, ignoring empty strings or numbers less than or equal to zero and keeping the old valid value). We can also restrict access using private set or get-only properties when a value shouldn't be changed freely from outside, like DeliveryFee or TrackingCode. And if we need to update the internal implementation later, outside code keeps working without changes because it only talks to the properties.
*/

using System;

namespace SmartDelivery
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryCenter center = new DeliveryCenter();

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter shipment {i} data");

                Console.Write("Tracking code: ");
                string trackingCode = Console.ReadLine() ?? "";

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";

                Console.Write("Weight: ");
                double.TryParse(Console.ReadLine(), out double weight);

                Console.Write("Delivery fee: ");
                decimal.TryParse(Console.ReadLine(), out decimal deliveryFee);

                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";

                Console.Write("Building number: ");
                int.TryParse(Console.ReadLine(), out int buildingNumber);

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, address);

                Console.WriteLine();

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                    shipment.PrintShipment();
                }
                else
                {
                    Console.WriteLine("Delivery center is full. Could not add shipment.");
                }

                Console.WriteLine();
            }

            Console.WriteLine("--- Struct copy test ---");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;
            copy.BuildingNumber = 20;
            copy.Street = "Makram Ebeid Street";

            Console.WriteLine($"Original address: {original.GetFullAddress()}");
            Console.WriteLine($"Copied address: {copy.GetFullAddress()}");
        }
    }
}
