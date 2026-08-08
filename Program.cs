using OOP_01;
using System;

namespace OOP_02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Ques1
            /*
           a) What is the difference between a class and a struct?
             Class: A reference type. When you create an object from a class, the variable stores a reference to the object. Classes support inheritance and are suitable for larger, more complex objects.
             Struct: A value type. When you copy a struct, its data is copied into a new variable. Structs do not support class inheritance and are usually used for small, simple data structures.
             
            b) Why are classes more suitable than structs for large applications?
             
             Classes are more suitable because they support inheritance, polymorphism, encapsulation, and reference-type behavior. They also make it easier to manage complex objects and relationships between different parts of a large application.
             
             */
            #endregion

            #region Ques2
            /*
             a) Which class is the parent class?
                Shipment is the parent class.
                
             b) Which class is the child class?
                ExpressShipment is the child class because it inherits from Shipment.
                
             c) What members are inherited by ExpressShipment?
                ExpressShipment inherits the TrackingCode property from Shipment.
                 It also has its own property (ExtraFee)
                
             d) Why is inheritance better than duplicating the same code in multiple classes?
                Inheritance allows us to reuse code from the parent class instead of writing the same code again. This makes the program shorter, easier to maintain, and reduces code duplication.
             
             
             
             */
            #endregion


           
             #region Smart Delivery Management System

                DeliveryCenter center = new DeliveryCenter();

                Console.WriteLine("Enter Delivery Center Name:");
                center.CenterName = Console.ReadLine();
                Console.WriteLine();

            #region Create Standard Shipment

            Console.WriteLine("Standard Shipment Data:");
            Console.WriteLine();
            Console.WriteLine("Enter Tracking Code:");
               
            string standardCode = Console.ReadLine();
                Console.WriteLine("Enter Description:");
                string standardDesc = Console.ReadLine();

                decimal standardWeight;
                do
                {
                    Console.WriteLine("Enter Weight (KG):");
                } while (!decimal.TryParse(Console.ReadLine(), out standardWeight));

                decimal standardFee;
                do
                {
                    Console.WriteLine("Enter Delivery Fee (EGP):");
                } while (!decimal.TryParse(Console.ReadLine(), out standardFee));

                Console.WriteLine("Enter City:");
                string standardCity = Console.ReadLine();
                Console.WriteLine("Enter Street:");
                string standardStreet = Console.ReadLine();

                int standardBuildingNumber;
                do
                {
                    Console.WriteLine("Enter Building Number:");
                } while (!int.TryParse(Console.ReadLine(), out standardBuildingNumber));

                DeliveryAddress standardAddress = new DeliveryAddress(standardCity, standardStreet, standardBuildingNumber);
                StandardShipment standardShipment = new StandardShipment(standardCode, standardDesc, standardWeight, standardFee, standardAddress);
                Console.WriteLine();
            #endregion

            #region Create Express Shipment

            Console.WriteLine("Express Shipment Data:");
            Console.WriteLine();

            Console.WriteLine("Enter Tracking Code:");
                string expressCode = Console.ReadLine();
                Console.WriteLine("Enter Description:");
                string expressDesc = Console.ReadLine();

                decimal expressWeight;
                do
                {
                    Console.WriteLine("Enter Weight (KG):");
                } while (!decimal.TryParse(Console.ReadLine(), out expressWeight));

                decimal expressFee;
                do
                {
                    Console.WriteLine("Enter Delivery Fee (EGP):");
                } while (!decimal.TryParse(Console.ReadLine(), out expressFee));

                Console.WriteLine("Enter City:");
                string expressCity = Console.ReadLine();
                Console.WriteLine("Enter Street:");
                string expressStreet = Console.ReadLine();

                int expressBuildingNumber;
                do
                {
                    Console.WriteLine("Enter Building Number:");
                } while (!int.TryParse(Console.ReadLine(), out expressBuildingNumber));

                decimal expressExtraFee;
                do
                {
                    Console.WriteLine("Enter Extra Fee (EGP):");
                } while (!decimal.TryParse(Console.ReadLine(), out expressExtraFee));

                DeliveryAddress expressAddress = new DeliveryAddress(expressCity, expressStreet, expressBuildingNumber);
                ExpressShipment expressShipment = new ExpressShipment(expressCode, expressDesc, expressWeight, expressFee, expressAddress, expressExtraFee);
                Console.WriteLine();
            #endregion

            #region Create International Shipment

            Console.WriteLine("International Shipment Data:");
            Console.WriteLine();

            Console.WriteLine("Enter Tracking Code:");
                string internationalCode = Console.ReadLine();
                Console.WriteLine("Enter Description:");
                string internationalDesc = Console.ReadLine();

                decimal internationalWeight;
                do
                {
                    Console.WriteLine("Enter Weight (KG):");
                } while (!decimal.TryParse(Console.ReadLine(), out internationalWeight));

                decimal internationalFee;
                do
                {
                    Console.WriteLine("Enter Delivery Fee (EGP):");
                } while (!decimal.TryParse(Console.ReadLine(), out internationalFee));

                Console.WriteLine("Enter City:");
                string internationalCity = Console.ReadLine();
                Console.WriteLine("Enter Street:");
                string internationalStreet = Console.ReadLine();

                int internationalBuildingNumber;
                do
                {
                    Console.WriteLine("Enter Building Number:");
                } while (!int.TryParse(Console.ReadLine(), out internationalBuildingNumber));

                Console.WriteLine("Enter Destination Country:");
                string destinationCountry = Console.ReadLine();

                decimal customsFee;
                do
                {
                    Console.WriteLine("Enter Customs Fee (EGP):");
                } while (!decimal.TryParse(Console.ReadLine(), out customsFee));

                DeliveryAddress internationalAddress = new DeliveryAddress(internationalCity, internationalStreet, internationalBuildingNumber);
                InternationalShipment internationalShipment = new InternationalShipment(internationalCode, internationalDesc, internationalWeight, internationalFee, internationalAddress, destinationCountry, customsFee);
                Console.WriteLine();
            #endregion

            Console.Clear();

            #region Add Shipments
            center.AddShipment(standardShipment);
            Console.WriteLine("Shipment Added Successfully.");
            center.AddShipment(expressShipment);
            Console.WriteLine("Shipment Added Successfully.");
            center.AddShipment(internationalShipment);
            Console.WriteLine("Shipment Added Successfully.");
            Console.WriteLine();
# endregion

            #region Print All Shipments
            Console.WriteLine("==========================================");
                Console.WriteLine($"Delivery Center : {center.CenterName}");
                Console.WriteLine("==========================================");
                center.PrintAllShipments();
                #endregion

                #region Search Shipment
                Console.WriteLine("Enter Tracking Code to Search:");
                string searchCode = Console.ReadLine();
                Shipment foundShipment = center[searchCode];
           
           
                if (foundShipment != null)
                {
                    Console.WriteLine();
                    if (foundShipment is StandardShipment foundStandard)
                    {
                        foundStandard.PrintStandardShipment();
                    }
                    else if (foundShipment is ExpressShipment foundExpress)
                    {
                        foundExpress.PrintExpressShipment();
                    }
                    else if (foundShipment is InternationalShipment foundInternational)
                    {
                        foundInternational.PrintInternationalShipment();
                    }
                    else
                    {
                        foundShipment.PrintShipment();
                    }
                }
                else
                {
                    Console.WriteLine("Shipment Not Found.");
                }
                Console.WriteLine();
                #endregion

                #region Remove Shipment
                Console.WriteLine("Enter Tracking Code to Remove:");
                string removeCode = Console.ReadLine();
                bool removed = center.RemoveShipment(removeCode);
                Console.WriteLine(removed ? "Shipment Removed Successfully." : "Shipment Not Found.");
                Console.WriteLine();
                #endregion

                #region Print Remaining Shipments
                Console.WriteLine("==========================================");
                Console.WriteLine("Remaining Shipments");
                Console.WriteLine("==========================================");
                Console.WriteLine();
                center.PrintAllShipments();
                #endregion

                #endregion
            }
        }
    }