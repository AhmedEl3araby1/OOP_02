using System;

namespace OOP_01
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        #region Properties
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }
        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }
        #endregion

        #region CTOR
        public InternationalShipment(string code, string desc, decimal weight, decimal fee, DeliveryAddress address, string country, decimal customsFee) : base(code, desc, weight, fee, address)
        {
            DestinationCountry = country;
            CustomsFee = customsFee;
        }
        #endregion

        #region GetInternationalCost
        public decimal GetInternationalCost()
        {
            return DeliveryFee + (Weight * 5) + CustomsFee;
        }
        #endregion

        #region PrintInternationalShipment
        public void PrintInternationalShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Weight : {Weight} KG");
            Console.WriteLine($"Delivery Fee : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee : {CustomsFee} EGP");
            Console.WriteLine($"Destination : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {GetInternationalCost()} EGP");
        }
        #endregion
    }
}