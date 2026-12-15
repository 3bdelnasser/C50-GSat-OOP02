using static C50_GSat_OOP02.Program;

namespace C50_GSat_OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            /*a) What is the difference between a class and a struct?
             Class:
                1. Reference type
                2. support inheritance
                3. data stored in heap
            Struct:
                1. Value type
                2. doesn't support inheritance
                3. data stored in stack

            b) Why are classes more suitable than structs for large applications?
            => Because class deals with heap and data is dynamically allocated
             */
            #endregion

            #region Question 2
            /*
             * a) Which class is the parent class?
             * => "Shipment" is the parent class.
             * 
             * b) Which class is the child class?
             * => "ExpressShipment" is the child class.
             * 
             * c) What members are inherited by ExpressShipment?
             * => TrackingCode
             * 
             * d) Why is inheritance better than duplicating the same code in multiple classes?
             * => For the sake of reusability and to avoid code duplication.
             */
            #endregion

            #region Part 2 : Practical
            DeliveryCenter deliveryCenter = new DeliveryCenter();

            Console.Write("Enter Name of Delivery Center: ");
            deliveryCenter.centerName = Console.ReadLine()!;

            Console.Write($"Enter Max Capacity For {deliveryCenter.centerName} Delivery Center: ");
            deliveryCenter.Size = int.Parse(Console.ReadLine()!);

            DeliveryAddress address1 = new DeliveryAddress()
            {
                city = "Cairo",
                street = "Tahrir",
                buildingNumber = 20
            };
            DeliveryAddress address2 = new DeliveryAddress()
            {
                city = "Alexandria",
                street = "Moharam Bey",
                buildingNumber = 8
            };
            DeliveryAddress address3 = new DeliveryAddress()
            {
                city = "Qena",
                street = "Benzaion",
                buildingNumber = 3
            };

            Console.Write("Enter tracking code for Shipment No. 1: ");
            string trackingCode = Console.ReadLine()!;

            Console.Write("Enter description for Shipment No. 1: ");
            string description = Console.ReadLine()!;

            Console.Write("Enter weight for Shipment No. 1: ");
            decimal weight = decimal.Parse(Console.ReadLine()!);

            Console.Write("Enter delivery fee for Shipment No. 1: ");
            decimal deliveryFee = decimal.Parse(Console.ReadLine()!);

            StandardShipment standard = new StandardShipment(trackingCode, description, weight, deliveryFee, address1);



            Console.Write("Enter tracking code for Shipment No. 2: ");
            trackingCode = Console.ReadLine()!;

            Console.Write("Enter description for Shipment No. 2: ");
            description = Console.ReadLine()!;

            Console.Write("Enter weight for Shipment No. 2: ");
            weight = decimal.Parse(Console.ReadLine()!);

            Console.Write("Enter delivery fee for Shipment No. 2: ");
            deliveryFee = decimal.Parse(Console.ReadLine()!);

            Console.Write("Enter extra fee for Shipment No. 2: ");
            decimal extraFee = decimal.Parse(Console.ReadLine()!);

            ExpressShipment express = new ExpressShipment(trackingCode, description, weight, deliveryFee, address2, extraFee);



            Console.Write("Enter tracking code for Shipment No. 3: ");
            trackingCode = Console.ReadLine()!;

            Console.Write("Enter description for Shipment No. 3: ");
            description = Console.ReadLine()!;

            Console.Write("Enter weight for Shipment No. 3: ");
            weight = decimal.Parse(Console.ReadLine()!);

            Console.Write("Enter delivery fee for Shipment No. 3: ");
            deliveryFee = decimal.Parse(Console.ReadLine()!);

            Console.Write("Enter custom fee for Shipment No. 3: ");
            decimal customsFee = decimal.Parse(Console.ReadLine()!);

            Console.Write("Enter destination country for Shipment No. 3: ");
            string destinationCountry = Console.ReadLine()!;

            InternationalShipment international = new InternationalShipment(trackingCode, description, weight, deliveryFee, address3, customsFee, destinationCountry);

            Console.WriteLine("=================All Shipments=================");
            deliveryCenter.AddShipment(standard);
            deliveryCenter.AddShipment(express);
            deliveryCenter.AddShipment(international);

            deliveryCenter.PrintAllShipments();

            Console.WriteLine("=================Search using indexer=================");

            deliveryCenter[trackingCode].PrintShipment();

            Console.WriteLine("=================Remove Shipment=================");

            deliveryCenter.RemoveShipment(trackingCode);

            Console.WriteLine("=================Print remaining shipments=================");

            deliveryCenter.PrintAllShipments();



            #endregion
        }

        #region Question 1
        public struct DeliveryAddress
        {
            internal string city;
            internal string street;
            internal int buildingNumber;

            internal DeliveryAddress(string city, string street, int buildingNumber)
            {
                this.city = city;
                this.street = street;
                this.buildingNumber = buildingNumber;
            }

            internal string GetFullAdress()
            {
                return $"City: {city} | Street: {street} | Building Number: {buildingNumber}";
            }
        }

        public class Shipment
        {
            string? trackingCode;
            string? description;
            decimal weight;
            decimal deliveryFee;
            DeliveryAddress destination;

            public DeliveryAddress Destination
            {
                get
                {
                    return destination;
                }
                set
                {
                    destination = value;
                }
            }

            public string TrackingCode
            {
                get
                {
                    return trackingCode!;
                }
                set
                {
                    if (value is not null && value != " " && value != string.Empty)
                        trackingCode = value;
                }
            }

            public string Description
            {
                get
                {
                    return description!;
                }
                set
                {
                    if (value is not null && value != " " && value != string.Empty)
                        description = value;
                }
            }

            public decimal Weight
            {
                get
                {
                    return weight;
                }
                set
                {
                    if (value > 0)
                        weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get
                {
                    return deliveryFee;
                }
                set
                {
                    if (value > 0)
                        deliveryFee = value;
                }
            }

            public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5m);

            public Shipment(string trackingCode)
            {
                TrackingCode = trackingCode;
                Description = "Unknown";
                Weight = 1;
                DeliveryFee = 50m;
                Destination = default!;
            }

            public Shipment(
                string trackingCode, 
                string description, 
                decimal weight, 
                decimal deliveryFee, 
                DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                DeliveryFee = newFee;
            }

            public void PrintShipment()
            {
                Console.WriteLine($"Tracking Code: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight}");
                Console.WriteLine($"Delivery Fee: {DeliveryFee}");
                Console.WriteLine($"Destination: {destination.GetFullAdress()}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            }
        }

        class DeliveryCenter
        {
            private const int SHIPMENT_MAX_SIZE = 20;
            public string? centerName;

            private Shipment[] Shipment;
            private int size;
            public int Size
            {
                get
                {
                    return size;
                }
                set
                {
                    if (value > 0 && value <= SHIPMENT_MAX_SIZE)
                        size = value;
                }
            }
            public DeliveryCenter(int size)
            {
                Size = size;
                Shipment = new Shipment[this.size];
            }

            public DeliveryCenter()
            {
                Shipment = new Shipment[SHIPMENT_MAX_SIZE];
            }

            public Shipment this[int position]
            {
                get
                {
                    if (position >= 0 && position < Shipment.Length)
                        return Shipment[position];
                    else
                        return default!;
                }
                set
                {
                    if (position >= 0 && position < Shipment.Length)
                        Shipment[position] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    foreach (Shipment item in Shipment)
                    {
                        if (item.TrackingCode == trackingCode)
                        {
                            return item;
                        }
                    }
                    return default!;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                for (int i = 0; i < Shipment.Length; i++)
                {
                    if (Shipment[i] == null)
                    {
                        Shipment[i] = shipment;
                        return true;
                    }
                }
                return false;
            }

            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < Shipment.Length; i++)
                {
                    if (Shipment[i].TrackingCode == trackingCode)
                    {
                        Shipment[i] = null!;
                        return true;
                    }
                }
                return false;
            }

            public void PrintAllShipments()
            {
                for (int i = 0; i < Shipment.Length; i++)
                {
                    if (Shipment[i] != null)
                    {
                        Shipment[i].PrintShipment();
                    }
                }
            }
        }

        class StandardShipment : Shipment
        {
            public StandardShipment(string trackingCode, 
                string description, 
                decimal weight, 
                decimal deliveryFee, 
                DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
            {

            }
        }

        class ExpressShipment : Shipment
        {
            public ExpressShipment(
                string trackingCode, 
                string description, 
                decimal weight, 
                decimal deliveryFee, 
                DeliveryAddress destination, 
                decimal ExtraFee) : base(trackingCode, description, weight, deliveryFee, destination)
            {
                extraFee = ExtraFee;
            }

            

            private decimal extraFee;

            public decimal ExtraFee
            {
                get => extraFee;
                set
                {
                    if (value >= 0)
                    {
                        extraFee = value;
                    }
                }
            }

            public override decimal EstimatedCost => base.EstimatedCost + extraFee;
        }

        class InternationalShipment : Shipment
        {

            private string? destinationCountry;
            private decimal customsFee;
            public string DestinationCountry
            {
                get => destinationCountry!;
                set
                {
                    if (value is not null && value != string.Empty && value != " ")
                    {
                        destinationCountry = value;
                    }
                }
            }
            public decimal CustomsFee {
                get => customsFee;
                set
                {
                    if (value >= 0)
                    {
                        customsFee = value;
                    }
                }
            }

            public override decimal EstimatedCost => base.EstimatedCost + customsFee;

            public InternationalShipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination,
                decimal CustomsFee,
                string DestinationCountry) : base(trackingCode, description, weight, deliveryFee, destination)
            {
                destinationCountry = DestinationCountry;
                customsFee = CustomsFee;
            }
        }
        #endregion
    }
}
