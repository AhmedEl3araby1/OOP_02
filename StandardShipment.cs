using System;

namespace OOP_01
{
    public class StandardShipment : Shipment
    {
        #region CTOR
        public StandardShipment(string code, string desc, decimal weight, decimal fee, DeliveryAddress address) : base(code, desc, weight, fee, address)
        {
        }
        #endregion

        #region PrintStandardShipment
        public void PrintStandardShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Weight : {Weight} KG");
            Console.WriteLine($"Delivery Fee : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
        #endregion
    }
}