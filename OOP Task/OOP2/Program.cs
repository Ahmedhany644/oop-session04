namespace OOP2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question_1
            // Answer the following questions:
            // a) What is the difference between a class and a struct?
            // b) Why are classes more suitable than structs for large applications?

            //SOLUTION

            // a)
            // - class is a reference type (stored on the heap, variables hold a reference to the object).
            //   struct is a value type (stored where it is declared, usually the stack, and assignment copies it).
            // - class supports inheritance. struct does NOT (it can only implement interfaces).
            // - class default value is null. struct always has a value (default zeros).
            // - struct is best for small, simple value objects (like DeliveryAddress).

            // b)
            // - Classes support inheritance and polymorphism (virtual / override), which large systems need for reuse.
            // - Passing a class around doesn't copy the data, so it's cheaper for big objects.
            // - Many parts of the app can share and update the same object.
            // - Structs get copied on every assignment / method call, which is costly and error-prone for big or complex types.

            #endregion

            #region question_2
            // Consider the following code:
            // public class Shipment { public string TrackingCode { get; set; } }
            // public class ExpressShipment : Shipment { public decimal ExtraFee { get; set; } }
            // a) Which class is the parent class?
            // b) Which class is the child class?
            // c) What members are inherited by ExpressShipment?
            // d) Why is inheritance better than duplicating the same code in multiple classes?

            //SOLUTION

            // a) Shipment
            // b) ExpressShipment
            // c) TrackingCode (the public property). ExpressShipment inherits all accessible members of Shipment,
            //    private members exist in the object but can't be accessed from the child. Constructors are not inherited.
            // d) - Write the code once and reuse it (DRY).
            //    - A fix or change in the parent applies to all children automatically.
            //    - Less code means fewer bugs and easier maintenance.
            //    - Models the "is-a" relationship (ExpressShipment is a Shipment) and enables polymorphism.

            #endregion

            #region practical_DeliveryAddress
            // Keep DeliveryAddress as a struct, since it represents a value object.
            // (the exact fields come from Assignment 01, adjust them to match yours)

            //SOLUTION

            //struct DeliveryAddress
            //{
            //    public string Street { get; set; }
            //    public string City { get; set; }
            //
            //    public DeliveryAddress(string street, string city)
            //    {
            //        Street = street;
            //        City = city;
            //    }
            //
            //    public override string ToString() => $"{Street}, {City}";
            //}

            #endregion

            #region practical_Shipment
            // 1. Shipment Class
            // Reuse your Shipment class from Assignment 01 (now a class instead of a struct).
            // Properties: TrackingCode, Description, Weight, DeliveryFee, Destination.
            // Keep all validation rules, Constructor Overloading, EstimatedCost property,
            // UpdateDeliveryFee(), PrintShipment().

            //SOLUTION

            //class Shipment
            //{
            //    private string _trackingCode;
            //    private string _description;
            //    private decimal _weight;
            //    private decimal _deliveryFee;
            //
            //    public string TrackingCode
            //    {
            //        get => _trackingCode;
            //        set
            //        {
            //            if (string.IsNullOrWhiteSpace(value))
            //                throw new ArgumentException("Tracking code cannot be empty.");
            //            _trackingCode = value;
            //        }
            //    }
            //
            //    public string Description
            //    {
            //        get => _description;
            //        set
            //        {
            //            if (string.IsNullOrWhiteSpace(value))
            //                throw new ArgumentException("Description cannot be empty.");
            //            _description = value;
            //        }
            //    }
            //
            //    public decimal Weight
            //    {
            //        get => _weight;
            //        set
            //        {
            //            if (value <= 0)
            //                throw new ArgumentException("Weight must be greater than 0.");
            //            _weight = value;
            //        }
            //    }
            //
            //    public decimal DeliveryFee
            //    {
            //        get => _deliveryFee;
            //        set
            //        {
            //            if (value < 0)
            //                throw new ArgumentException("Delivery fee cannot be negative.");
            //            _deliveryFee = value;
            //        }
            //    }
            //
            //    public DeliveryAddress Destination { get; set; }
            //
            //    // Constructor Overloading
            //    public Shipment(string trackingCode, string description)
            //        : this(trackingCode, description, 1, 0, default)
            //    {
            //    }
            //
            //    public Shipment(string trackingCode, string description, decimal weight,
            //                    decimal deliveryFee, DeliveryAddress destination)
            //    {
            //        TrackingCode = trackingCode;
            //        Description = description;
            //        Weight = weight;
            //        DeliveryFee = deliveryFee;
            //        Destination = destination;
            //    }
            //
            //    // virtual so the child classes can override it
            //    public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);
            //
            //    public void UpdateDeliveryFee(decimal newFee)
            //    {
            //        DeliveryFee = newFee;
            //    }
            //
            //    public virtual void PrintShipment()
            //    {
            //        Console.WriteLine($"Tracking Code : {TrackingCode}");
            //        Console.WriteLine($"Description   : {Description}");
            //        Console.WriteLine($"Weight        : {Weight} KG");
            //        Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            //        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            //    }
            //}

            #endregion

            #region practical_StandardShipment
            // StandardShipment: inherits from Shipment, no additional properties.
            // Constructor initializes all inherited members using constructor chaining.

            //SOLUTION

            //class StandardShipment : Shipment
            //{
            //    public StandardShipment(string trackingCode, string description, decimal weight,
            //                            decimal deliveryFee, DeliveryAddress destination)
            //        : base(trackingCode, description, weight, deliveryFee, destination)
            //    {
            //    }
            //
            //    public override void PrintShipment()
            //    {
            //        Console.WriteLine("Standard Shipment\n");
            //        base.PrintShipment();
            //    }
            //}

            #endregion

            #region practical_ExpressShipment
            // ExpressShipment: inherits from Shipment, adds ExtraFee (decimal, must be >= 0).
            // Override EstimatedCost: DeliveryFee + (Weight * 5) + ExtraFee
            // Constructor initializes all inherited members and ExtraFee.

            //SOLUTION

            //class ExpressShipment : Shipment
            //{
            //    private decimal _extraFee;
            //
            //    public decimal ExtraFee
            //    {
            //        get => _extraFee;
            //        set
            //        {
            //            if (value < 0)
            //                throw new ArgumentException("Extra fee must be greater than or equal to 0.");
            //            _extraFee = value;
            //        }
            //    }
            //
            //    public ExpressShipment(string trackingCode, string description, decimal weight,
            //                           decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            //        : base(trackingCode, description, weight, deliveryFee, destination)
            //    {
            //        ExtraFee = extraFee;
            //    }
            //
            //    public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;
            //
            //    public override void PrintShipment()
            //    {
            //        Console.WriteLine("Express Shipment\n");
            //        Console.WriteLine($"Tracking Code : {TrackingCode}");
            //        Console.WriteLine($"Description   : {Description}");
            //        Console.WriteLine($"Weight        : {Weight} KG");
            //        Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            //        Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            //        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            //    }
            //}

            #endregion

            #region practical_InternationalShipment
            // InternationalShipment: inherits from Shipment, adds DestinationCountry (string, not null/empty/whitespace)
            // and CustomsFee (decimal, must be >= 0).
            // Override EstimatedCost: DeliveryFee + (Weight * 5) + CustomsFee
            // Constructor initializes all inherited members and the new properties.

            //SOLUTION

            //class InternationalShipment : Shipment
            //{
            //    private string _destinationCountry;
            //    private decimal _customsFee;
            //
            //    public string DestinationCountry
            //    {
            //        get => _destinationCountry;
            //        set
            //        {
            //            if (string.IsNullOrWhiteSpace(value))
            //                throw new ArgumentException("Destination country cannot be null, empty, or whitespace.");
            //            _destinationCountry = value;
            //        }
            //    }
            //
            //    public decimal CustomsFee
            //    {
            //        get => _customsFee;
            //        set
            //        {
            //            if (value < 0)
            //                throw new ArgumentException("Customs fee must be greater than or equal to 0.");
            //            _customsFee = value;
            //        }
            //    }
            //
            //    public InternationalShipment(string trackingCode, string description, decimal weight,
            //                                 decimal deliveryFee, DeliveryAddress destination,
            //                                 string destinationCountry, decimal customsFee)
            //        : base(trackingCode, description, weight, deliveryFee, destination)
            //    {
            //        DestinationCountry = destinationCountry;
            //        CustomsFee = customsFee;
            //    }
            //
            //    public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;
            //
            //    public override void PrintShipment()
            //    {
            //        Console.WriteLine("International Shipment\n");
            //        Console.WriteLine($"Tracking Code       : {TrackingCode}");
            //        Console.WriteLine($"Description         : {Description}");
            //        Console.WriteLine($"Weight              : {Weight} KG");
            //        Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
            //        Console.WriteLine($"Destination Country : {DestinationCountry}");
            //        Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            //        Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
            //    }
            //}

            #endregion

            #region practical_DeliveryCenter
            // 3. DeliveryCenter Class
            // Members: CenterName (string), Shipments (Shipment[], private, max 20 shipments).
            // Keep the indexers and AddShipment() from Assignment 01.
            // Add RemoveShipment (by tracking code, returns true/false) and PrintAllShipments().

            //SOLUTION

            //class DeliveryCenter
            //{
            //    private Shipment[] _shipments = new Shipment[20];
            //
            //    public string CenterName { get; set; }
            //
            //    public DeliveryCenter(string centerName)
            //    {
            //        CenterName = centerName;
            //    }
            //
            //    // Indexer by position
            //    public Shipment this[int index]
            //    {
            //        get
            //        {
            //            if (index < 0 || index >= _shipments.Length)
            //                throw new IndexOutOfRangeException("Invalid index.");
            //            return _shipments[index];
            //        }
            //    }
            //
            //    // Indexer by tracking code (returns null if not found)
            //    public Shipment this[string trackingCode]
            //    {
            //        get
            //        {
            //            foreach (Shipment shipment in _shipments)
            //            {
            //                if (shipment != null && shipment.TrackingCode == trackingCode)
            //                {
            //                    return shipment;
            //                }
            //            }
            //            return null;
            //        }
            //    }
            //
            //    public bool AddShipment(Shipment shipment)
            //    {
            //        for (int i = 0; i < _shipments.Length; i++)
            //        {
            //            if (_shipments[i] == null)
            //            {
            //                _shipments[i] = shipment;
            //                Console.WriteLine("Shipment Added Successfully.");
            //                return true;
            //            }
            //        }
            //        Console.WriteLine("Delivery center is full.");
            //        return false;
            //    }
            //
            //    public bool RemoveShipment(string trackingCode)
            //    {
            //        for (int i = 0; i < _shipments.Length; i++)
            //        {
            //            if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
            //            {
            //                _shipments[i] = null;
            //                return true;
            //            }
            //        }
            //        return false;
            //    }
            //
            //    public void PrintAllShipments()
            //    {
            //        foreach (Shipment shipment in _shipments)
            //        {
            //            if (shipment != null)
            //            {
            //                shipment.PrintShipment();   // polymorphism: calls the right override
            //                Console.WriteLine("\n----------------------------------------\n");
            //            }
            //        }
            //    }
            //}

            #endregion

            #region practical_Main
            // 4. Demonstrate Class Relationships (Inheritance):
            // Shipment
            // ├── StandardShipment
            // ├── ExpressShipment
            // └── InternationalShipment
            //
            // 5. In Main:
            // 1. Create a DeliveryCenter.
            // 2. Read the center name from the user.
            // 3. Create one StandardShipment.
            // 4. Create one ExpressShipment.
            // 5. Create one InternationalShipment.
            // 6. Read all shipment data from the user.
            // 7. Add the shipments to the delivery center.
            // 8. Print all shipments.
            // 9. Search for a shipment using the existing tracking code indexer.
            // 10. Remove one shipment using its tracking code.
            // 11. Print the remaining shipments.

            //SOLUTION

            //Console.WriteLine("Enter Delivery Center Name:");
            //DeliveryCenter center = new DeliveryCenter(Console.ReadLine());
            //
            //// Standard
            //Console.WriteLine("\n--- Standard Shipment ---");
            //StandardShipment standard = new StandardShipment(
            //    ReadText("Tracking Code"),
            //    ReadText("Description"),
            //    ReadDecimal("Weight"),
            //    ReadDecimal("Delivery Fee"),
            //    ReadAddress());
            //
            //// Express
            //Console.WriteLine("\n--- Express Shipment ---");
            //ExpressShipment express = new ExpressShipment(
            //    ReadText("Tracking Code"),
            //    ReadText("Description"),
            //    ReadDecimal("Weight"),
            //    ReadDecimal("Delivery Fee"),
            //    ReadAddress(),
            //    ReadDecimal("Extra Fee"));
            //
            //// International
            //Console.WriteLine("\n--- International Shipment ---");
            //InternationalShipment international = new InternationalShipment(
            //    ReadText("Tracking Code"),
            //    ReadText("Description"),
            //    ReadDecimal("Weight"),
            //    ReadDecimal("Delivery Fee"),
            //    ReadAddress(),
            //    ReadText("Destination Country"),
            //    ReadDecimal("Customs Fee"));
            //
            //Console.WriteLine();
            //center.AddShipment(standard);
            //center.AddShipment(express);
            //center.AddShipment(international);
            //
            //Console.WriteLine("\n========================================");
            //Console.WriteLine($"Delivery Center : {center.CenterName}");
            //Console.WriteLine("========================================");
            //center.PrintAllShipments();
            //
            //// Search using the tracking code indexer
            //Console.WriteLine("Enter Tracking Code to Search:");
            //Shipment found = center[Console.ReadLine()];
            //if (found != null)
            //    found.PrintShipment();
            //else
            //    Console.WriteLine("Shipment not found.");
            //
            //// Remove
            //Console.WriteLine("\nEnter Tracking Code to Remove:");
            //if (center.RemoveShipment(Console.ReadLine()))
            //    Console.WriteLine("\nShipment Removed Successfully.");
            //else
            //    Console.WriteLine("\nShipment not found.");
            //
            //Console.WriteLine("\n========================================");
            //Console.WriteLine("Remaining Shipments");
            //Console.WriteLine("========================================");
            //center.PrintAllShipments();
            //
            //// Helper methods (local functions, put them at the end of Program.cs)
            //static string ReadText(string label)
            //{
            //    Console.Write($"{label}: ");
            //    return Console.ReadLine();
            //}
            //
            //static decimal ReadDecimal(string label)
            //{
            //    Console.Write($"{label}: ");
            //    return decimal.Parse(Console.ReadLine());
            //}
            //
            //static DeliveryAddress ReadAddress()
            //{
            //    return new DeliveryAddress(ReadText("Street"), ReadText("City"));
            //}

            #endregion
        }
    }
}
