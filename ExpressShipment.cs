using System;

namespace OOP_01
{
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        #region Properties
        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }
        #endregion

        #region CTOR
        public ExpressShipment(string code, string desc, decimal weight, decimal fee, DeliveryAddress address, decimal extraFee) : base(code, desc, weight, fee, address)
        {
            ExtraFee = extraFee;
        }
        #endregion

        #region GetExpressCost
        public decimal GetExpressCost()
        {
            return DeliveryFee + (Weight * 5) + ExtraFee;
        }
        #endregion

        #region PrintExpressShipment
        public void PrintExpressShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Weight : {Weight} KG");
            Console.WriteLine($"Delivery Fee : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee : {ExtraFee} EGP");
            Console.WriteLine($"Destination : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {GetExpressCost()} EGP");
        }
        #endregion
    }
}