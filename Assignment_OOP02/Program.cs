using System;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.IO;
using System.Reflection;
using System.Xml.Linq;
using static System.Formats.Asn1.AsnWriter;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {



            #region Part 01 : Theoretical Questions
            #region Q1 : Consider the following class:
            //#(a) Identify at least two problems with this design from an encapsulation perspective.?

            //=>1.Public Fields:
            //Data members are exposed directly,
            //allowing external code to modify them without restrictions.

            //=>2.Lack of Validation:
            //The class fails to enforce data integrity or business logic.


            //#(b) Describe how you would fix this class to follow proper encapsulation principles.
            //You do not need to write the full code.?

            //=>1.Data Hiding(Private Fields)
            //Change the access modifier of your variables to private.
            //This ensures that data cannot be accessed or
            //corrupted directly from outside the class.

            //=>2.Controlled Access(Methods / Properties)
            //Provide access to the data only through public methods(like Getters and Setters) or
            //properties.This acts as a protective shield for your data.

            //Implementation Example:

            //private decimal balance; 

            //public void Deposit(decimal amount)
            //{
            //    if (amount > 0) 
            //    {
            //        balance += amount;
            //    }
            //}

            //public decimal GetBalance()
            //{
            //    return balance;
            //}


            //#(c) Explain why exposing fields directly(as public) is considered a bad practice in OOP.?

            //=>1.Breaks Encapsulation:
            //The data is not protected. Any code can change it.

            //=>2.Invalid Data:
            //Incorrect values ​​may occur.

            //=>3.No Control:
            //No rules or validation. 
            #endregion

            #region Q2

            //#Q02: What is the difference between a field and a property in C#?
            //Can a property contain logic?
            //Give an example of a read-only property that returns a calculated value.

            //Difference between Field and Property?
            //*1.Field:
            //A variable used to store data inside a class.
            //Usually declared as private.
            //Does not provide control over how the data is accessed or modified.

            //*2.Property:
            //A member that provides controlled access to a field.
            //Uses get and set accessors.
            //Can include validation and business logic.

            // Can a property contain logic?
            //Yes, a property can contain logic inside its get and set accessors.
            //This allows validation of values or performing calculations before assigning or returning data.

            //Example
            //private double salary;
            //public double AnnualSalary
            //{
            // get { return salary * 12; }
            //} 
            #endregion

            #region Q3
            //(A) What is `this[int index]` called? Explain its purpose.?

            //Definition:
            //The syntax this[int index] is called an Indexer.It is a special type of 
            //member that allows an object to be treated like an array or a collection.

            //Simplified Access:
            //It provides an intuitive way to get or
            //set values within an internal collection(like an array or a list) without exposing the collection itself.

            //(B) What happens if someone writes `register[10] = "Ali";` ? How would you make the indexer safer?

            //1.Boundary Checking:
            //Explicitly verifies index >= 0 && index < names.Length.
            //2.Graceful Failure:
            //Instead of crashing the entire application,
            //the get accessor returns a descriptive string(or null), and the set accessor simply ignores the invalid operation.
            //3.Encapsulation:
            //The internal array remains protected from improper external usage.

            //(C)Can a class have more than one indexer? If yes, give an example of when that would be useful.?

            //Indexer Overloading:
            //Yes, a class can have multiple indexers.This is known as Indexer Overloading.
            //Similar to method overloading, the requirement is that each indexer must have a different signature (a different number or type of parameters).

            // public string this[int index]
            //{
            //    get { return names[index]; }
            //}

            //Example:
            // public string this[string name]
            //{
            //    get
            //    {
            //        foreach (var item in names)
            //        {
            //            if (item == name)
            //                return item;
            //        }
            //        return "Not Found";
            //    }
            //} 
            #endregion

            #region Q4
            //(A) What does the `static` keyword mean on `TotalOrders`?
            //How is it different from the `Item` field ?

            //The static keyword means that the field belongs to the class itself, not to individual objects.

            //| ( Feature ) : ( static int TotalOrders )   | ( public string Item )       
            //|                      1                                2
            //| Ownership | Shared by the class.           | Owned by each object.        
            //| Memory    | One copy only.                 | Separate copy object.    
            //| Access    | Order.TotalOrders.             | myOrder.Item.              
            //| Purpose   | Stores shared/global data.     | Stores object-specific data. 


            //(b) Can a static method inside `Order` access the `Item` field directly? Why or why not?

            //No, a static method cannot access the Item field directly.
            // Explanation:
            //Static methods belong to the class level.
            //Non-static fields (like Item) belong to object instances.
            //Therefore, a static method does not have this reference.
            //And thus, it does not know which object it is using to access the Item. 
            #endregion
            #endregion

            #region Part 02

            //Part 02 : Practical(Extending the Movie Ticket Booking System)

            //Cinema myCinema = new Cinema();

            //for (int i = 1; i <= 3; i++)
            //{
            //    Console.WriteLine($"Enter data for Ticket {i}:");
            //    Console.Write("Movie Name: ");
            //    string name = Console.ReadLine()!;

            //    Console.Write("Ticket Type (0:Standard, 1:VIP, 2:IMAX): ");
            //    TicketType type = (TicketType)int.Parse(Console.ReadLine()!);

            //    Console.Write("Seat Row (A-Z): ");
            //    char row = char.Parse(Console.ReadLine()!);

            //    Console.Write("Seat Number: ");
            //    int num = int.Parse(Console.ReadLine()!);

            //    Console.Write("Price: ");
            //    double price = double.Parse(Console.ReadLine()!);

            //    myCinema.AddTicket(new Ticket(name, type, new Seat(row, num), price));
            //    Console.WriteLine();
            //}

            //Console.WriteLine("========= All Tickets =========");
            //for (int i = 0; i < 3; i++)
            //{
            //    myCinema[i]?.PrintTicket();
            //}

            //Console.Write("\nEnter movie name to search: ");
            //string search = Console.ReadLine()!;
            //var found = myCinema[search];
            //if (found != null)
            //    Console.WriteLine($"Found: Ticket #{found.TicketId} | {found.MovieName} | Seat: {found.Seat}");
            //else
            //    Console.WriteLine("Not Found");


            //Console.WriteLine($"\nTotal Tickets Sold: {Ticket.GetTotalTicketsSold()}");
            //Console.WriteLine($"Reference 1: {BookingHelper.GenerateBookingReference()}");
            //Console.WriteLine($"Reference 2: {BookingHelper.GenerateBookingReference()}");

            //double groupPrice = BookingHelper.CalcGroupDiscount(5, 80);
            //Console.WriteLine($"Group price for 5 tickets @ 80: {groupPrice}"); 
            #endregion





        }
    }
}
