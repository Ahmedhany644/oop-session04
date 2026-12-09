namespace oop4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question_1
            // Q1 Abstraction
            // a) What is Abstraction in Object-Oriented Programming?
            // b) Why is abstraction considered one of the four pillars of OOP?

            //SOLUTION

            // a) Abstraction means showing only the essential features of an object and hiding the
            //    implementation details. In C# it's done with abstract classes and interfaces:
            //    you define WHAT an object must do, and each child class decides HOW it does it.
            //    Example: every Shipment must have an EstimatedCost, but each type calculates it differently.

            // b) - It reduces complexity: the code that uses an object only needs to know its contract,
            //      not how it works inside.
            //    - It makes the code flexible and easy to extend: new shipment types can be added without
            //      changing the code that uses Shipment.
            //    - It works with the other pillars (inheritance, polymorphism, encapsulation) to build
            //      maintainable and loosely coupled systems.

            #endregion

            #region question_2
            // Q2 Abstract Classes vs. Interfaces
            // a) What is the difference between an Abstract Class and an Interface?
            // b) When would you choose an Interface instead of an Abstract Class?
            // c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?

            //SOLUTION

            // a) Abstract Class:
            //    - Can have fields, constructors, normal (implemented) members and abstract members.
            //    - Can have access modifiers on its members.
            //    - Used for a closely related family of classes that share state and behavior ("is-a").
            //    Interface:
            //    - A pure contract: defines what a class must implement (no fields, no constructors).
            //    - Members are public by default.
            //    - Used to define a capability that unrelated classes can share ("can-do").
            //    Neither can be instantiated directly.

            // b) Choose an Interface when:
            //    - Unrelated classes need to share the same ability (ITrackable, IInsurable).
            //    - You need a class to have more than one contract.
            //    - You only want to define the contract without any shared code or state.

            // c) - A class can NOT inherit from multiple abstract classes (C# has no multiple class inheritance).
            //    - A class CAN implement multiple interfaces.

            #endregion

            #region practical_Interfaces
            // 4 Create ITrackable: string GetTrackingStatus();
            // 5 Create IInsurable: decimal CalculateInsurance();

            //SOLUTION

            //interface ITrackable
            //{
            //    string GetTrackingStatus();
            //}
            //
            //interface IInsurable
            //{
            //    decimal CalculateInsurance();
            //}

            #endregion

            #region practical_Shipment
            // 1 Convert Shipment into an Abstract Class
            // Members: TrackingCode, Description, Weight, DeliveryFee, Destination (keep all validation rules).
            // 2 Create Abstract Members: abstract decimal EstimatedCost, abstract void PrintShipment()

            //SOLUTION

            //abstract class Shipment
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
            //            Console.WriteLine("Tracking code cannot be empty.");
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
            //               Console.WriteLine("Description cannot be empty.");  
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
            //                Console.WriteLine("Weight must be greater than 0."); 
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
            //                 Console.WriteLine("Delivery fee cannot be negative.");   
            //            _deliveryFee = value;
            //        }
            //    }
            //
            //    public DeliveryAddress Destination { get; set; }
            //
            //    // Constructor Overloading (protected: an abstract class can't be instantiated,
            //    // only the child classes call these through constructor chaining)
            //    protected Shipment(string trackingCode, string description)
            //        : this(trackingCode, description, 1, 0, default)
            //    {
            //    }
            //
            //    protected Shipment(string trackingCode, string description, decimal weight,
            //                       decimal deliveryFee, DeliveryAddress destination)
            //    {
            //        TrackingCode = trackingCode;
            //        Description = description;
            //        Weight = weight;
            //        DeliveryFee = deliveryFee;
            //        Destination = destination;
            //    }
            //
            //    // Abstract members: each shipment type implements its own
            //    public abstract decimal EstimatedCost { get; }
            //    public abstract void PrintShipment();
            //
            //    public void UpdateDeliveryFee(decimal newFee)
            //    {
            //        DeliveryFee = newFee;
            //    }
            //}

            #endregion

            #region practical_StandardShipment
            // 3 Update All Shipment Types: StandardShipment implements EstimatedCost and PrintShipment(),
            // ITrackable and IInsurable (insurance = 5% of EstimatedCost).

            //SOLUTION

            //class StandardShipment : Shipment, ITrackable, IInsurable
            //{
            //    public StandardShipment(string trackingCode, string description, decimal weight,
            //                            decimal deliveryFee, DeliveryAddress destination)
            //        : base(trackingCode, description, weight, deliveryFee, destination)
            //    {
            //    }
            //
            //    public override decimal EstimatedCost => DeliveryFee + (Weight * 5);
            //
            //    public override void PrintShipment()
            //    {
            //        Console.WriteLine("Standard Shipment\n");
            //        Console.WriteLine($"Tracking Code : {TrackingCode}");
            //        Console.WriteLine($"Description   : {Description}");
            //        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            //    }
            //
            //    public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";
            //
            //    public decimal CalculateInsurance() => EstimatedCost * 0.05m;
            //}

            #endregion

            #region practical_ExpressShipment
            // ExpressShipment: ExtraFee >= 0, EstimatedCost = DeliveryFee + (Weight * 5) + ExtraFee,
            // implements ITrackable and IInsurable (insurance = 8% of EstimatedCost).

            //SOLUTION

            //class ExpressShipment : Shipment, ITrackable, IInsurable
            //{
            //    private decimal _extraFee;
            //
            //    public decimal ExtraFee
            //    {
            //        get => _extraFee;
            //        set
            //        {
            //            if (value < 0)

            //                 Console.WriteLine("Extra fee must be greater than or equal to 0.");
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
            //        Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            //        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            //    }
            //
            //    public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";
            //
            //    public decimal CalculateInsurance() => EstimatedCost * 0.08m;
            //}

            #endregion

            #region practical_InternationalShipment
            // InternationalShipment: DestinationCountry (not null/empty/whitespace), CustomsFee >= 0,
            // EstimatedCost = DeliveryFee + (Weight * 5) + CustomsFee,
            // implements ITrackable and IInsurable (insurance = 12% of EstimatedCost).

            //SOLUTION

            //class InternationalShipment : Shipment, ITrackable, IInsurable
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

            //            _destinationCountry = value;);
            //               Console.WriteLine("Destination country cannot be null, empty, or whitespace.");r whitespace.");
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

            //                Console.WriteLine("Customs fee must be greater than or equal to 0.");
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
            //        Console.WriteLine($"Destination Country : {DestinationCountry}");
            //        Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
            //    }
            //
            //    public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";
            //
            //    public decimal CalculateInsurance() => EstimatedCost * 0.12m;
            //}

            #endregion

            #region practical_DeliveryReport
            // 6 Create DeliveryReport
            // PrintShipment(ITrackable shipment): prints the tracking status of any shipment.
            // PrintInsurance(IInsurable shipment): prints the insurance cost of any shipment.

            //SOLUTION

            //static class DeliveryReport
            //{
            //    public static void PrintShipment(ITrackable shipment)
            //    {
            //        Console.WriteLine(shipment.GetTrackingStatus());
            //    }
            //
            //    public static void PrintInsurance(IInsurable shipment)
            //    {
            //        // "StandardShipment" -> "Standard Shipment"
            //        string label = shipment.GetType().Name.Replace("Shipment", " Shipment");
            //        Console.WriteLine($"{label} Insurance : {shipment.CalculateInsurance():F2} EGP");
            //    }
            //}

            #endregion

            #region practical_DeliveryCenter
            // 7 Update DeliveryCenter
            // Reuse the existing DeliveryCenter and add void PrintTrackingStatuses():
            // loops through all shipments and prints their tracking status using the ITrackable interface.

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

            //                      Console.WriteLine("Invalid index.");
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
            //                shipment.PrintShipment();
            //                Console.WriteLine("\n----------------------------------------\n");
            //            }
            //        }
            //    }
            //
            //    public void PrintTrackingStatuses()
            //    {
            //        foreach (Shipment shipment in _shipments)
            //        {
            //            if (shipment is ITrackable trackable)
            //            {
            //                DeliveryReport.PrintShipment(trackable);
            //                Console.WriteLine();
            //            }
            //        }
            //    }
            //}

            #endregion

            #region practical_Main
            // 8 Main() Checklist
            // a. Create one StandardShipment.
            // b. Create one ExpressShipment.
            // c. Create one InternationalShipment.
            // d. Add all shipments to the DeliveryCenter.
            // e. Print all shipment details.
            // f. Print the tracking status of every shipment.
            // g. Print the insurance cost of every shipment.
            // h. Store the shipment objects in an ITrackable[] array and print their tracking statuses.
            // i. Store the shipment objects in an IInsurable[] array and print their insurance values.

            //SOLUTION

            //DeliveryCenter center = new DeliveryCenter("Cairo Center");
            //
            //// a, b, c
            //StandardShipment standard = new StandardShipment(
            //    "SH001", "Laptop", 3, 80, new DeliveryAddress("Tahrir St", "Cairo"));
            //ExpressShipment express = new ExpressShipment(
            //    "SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Nasr St", "Giza"), 30);
            //InternationalShipment international = new InternationalShipment(
            //    "SH003", "Television", 8, 120, new DeliveryAddress("Main St", "Berlin"), "Germany", 100);
            //
            //// d
            //center.AddShipment(standard);
            //center.AddShipment(express);
            //center.AddShipment(international);
            //
            //// e
            //Console.WriteLine("\n========================================");
            //Console.WriteLine("Delivery Center");
            //Console.WriteLine("========================================\n");
            //center.PrintAllShipments();
            //
            //// f
            //Console.WriteLine("========================================\n");
            //Console.WriteLine("Tracking Status\n");
            //center.PrintTrackingStatuses();
            //
            //// g
            //Console.WriteLine("========================================\n");
            //Console.WriteLine("Insurance\n");
            //for (int i = 0; i < 3; i++)
            //{
            //    if (center[i] is IInsurable insurable)
            //    {
            //        DeliveryReport.PrintInsurance(insurable);
            //        Console.WriteLine();
            //    }
            //}
            //
            //// h: ITrackable[] array, same call, different behavior per object (polymorphism)
            //ITrackable[] trackables = { standard, express, international };
            //foreach (ITrackable t in trackables)
            //{
            //    DeliveryReport.PrintShipment(t);
            //}
            //
            //// i: IInsurable[] array
            //IInsurable[] insurables = { standard, express, international };
            //foreach (IInsurable i in insurables)
            //{
            //    DeliveryReport.PrintInsurance(i);
            //}
            //
            //Console.WriteLine("\n========================================\n");
            //Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            #endregion
        }
    }
}
