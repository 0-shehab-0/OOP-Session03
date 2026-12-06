#region Quistion 1
//Q1  Overloading, Overriding, and Binding 
//a)  What is the difference between Method Overloading and Method Overriding? 
//b)  What is the difference between Static Binding and Dynamic Binding?

// a) 1.Method Overloading : هو عمل أكثر من دالة بنفس الاسم داخل نفس الClass، ولكن باختلاف عدد أو نوع الParameters.

//2.Method Overriding : هو أن يقوم الChild Class بإعادة كتابة دالة موجودة في الـ Parent Class وتغيير طريقة تنفيذها.

//b) 1. Static Binding : هو تحديد الدالة التي سيتم تنفيذها أثناء مرحلة Compile Time (وقت الترجمة).

//2.Dynamic Binding : هو تحديد الدالة التي سيتم تنفيذها أثناء مرحلة Runtime (وقت تشغيل البرنامج).

#endregion

#region Quistion 2
//Q2  Sealed Classes and Methods 
//a)  What is the purpose of the sealed keyword when applied to a class?
//b)  What is the difference between a sealed class and a sealed method?
//c)  Can a sealed method be overridden? Why?

//a) sealed بتستخدم ليكون هذا اخر كلاس او ميثود لا يمكن الوراثه منه
//b) sealed class بتستخدم ليكون هذا اخر كلاس لا يمكن الوراثه منه
//   sealed method يمنع over ride للميثود دي 
//c لا، لا يمكن عمل Override للـ Sealed Method مرة أخرى؛ لأن كلمة sealed تمنع الكلاسات الأبناء من إعادة تغيير تنفيذ الدالة.

#endregion


#region Quistion 3
//Part 02

using System;

struct DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    public int BuildingNumber { get; set; }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("Invalid City");

        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Invalid Street");

        if (buildingNumber <= 0)
            throw new ArgumentException("Invalid Building Number");

        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{City}, {Street}, Building {BuildingNumber}";
    }
}

class Shipment
{
    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;
    private DeliveryAddress destination;

    public string TrackingCode
    {
        get { return trackingCode; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Invalid Tracking Code");

            trackingCode = value;
        }
    }

    public string Description
    {
        get { return description; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Invalid Description");

            description = value;
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Weight must be greater than 0");

            weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Invalid Delivery Fee");

            deliveryFee = value;
        }
    }

    public DeliveryAddress Destination
    {
        get { return destination; }
        set { destination = value; }
    }

    public Shipment()
    {
    }

    public Shipment(string trackingCode, string description,
        decimal weight, decimal deliveryFee,
        DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public virtual decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5);
        }
    }

    public void UpdateWeight(decimal newWeight)
    {
        Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    {
        if (extraPackingWeight < 0)
            throw new ArgumentException("Invalid Packing Weight");

        Weight = newWeight + extraPackingWeight;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        DeliveryFee = newFee;
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine("Tracking Code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight);
        Console.WriteLine("Delivery Fee: " + DeliveryFee);
        Console.WriteLine("Destination: " + Destination.GetFullAddress());
        Console.WriteLine("Estimated Cost: " + EstimatedCost);
    }
}

class StandardShipment : Shipment
{
    public StandardShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination
    ) : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        base.PrintShipment();
    }
}

class ExpressShipment : Shipment
{
    private decimal extraFee;

    public decimal ExtraFee
    {
        get { return extraFee; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Extra Fee cannot be negative");

            extraFee = value;
        }
    }

    public ExpressShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        decimal extraFee
    ) : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + ExtraFee;
        }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");

        base.PrintShipment();

        Console.WriteLine("Extra Fee: " + ExtraFee);
    }
}

class InternationalShipment : Shipment
{
    private string destinationCountry;
    private decimal customsFee;

    public string DestinationCountry
    {
        get { return destinationCountry; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Invalid Country");

            destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get { return customsFee; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Invalid Customs Fee");

            customsFee = value;
        }
    }

    public InternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        string destinationCountry,
        decimal customsFee
    ) : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + CustomsFee;
        }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");

        base.PrintShipment();

        Console.WriteLine("Destination Country: " + DestinationCountry);
        Console.WriteLine("Customs Fee: " + CustomsFee);
    }

    // Virtual Method
    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine("Customs Report");
        Console.WriteLine("Country: " + DestinationCountry);
        Console.WriteLine("Customs Fee: " + CustomsFee);
    }
}

class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        string destinationCountry,
        decimal customsFee
    ) : base(trackingCode, description, weight, deliveryFee,
             destination, destinationCountry, customsFee)
    {
    }

    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine("=== Priority Customs Report ===");
        base.GenerateCustomsReport();
        Console.WriteLine("Priority Processing: Yes");
    }
}

class Driver
{
    public int DriverId { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }

    public Driver(int driverId, string fullName, string phoneNumber)
    {
        DriverId = driverId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
}

class DeliveryCenter
{
    public string CenterName { get; set; }

  
    public Driver CenterDriver { get; set; }

    
    private Shipment[] shipments = new Shipment[20];

    private int count = 0;

    public DeliveryCenter(string centerName, Driver driver)
    {
        CenterName = centerName;
        CenterDriver = driver;
    }

    public Shipment this[int index]
    {
        get
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException();

            return shipments[index];
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                    return shipments[i];
            }

            return null;
        }
    }
    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null || count >= 20)
            return false;

        if (this[shipment.TrackingCode] != null)
            return false;

        shipments[count] = shipment;
        count++;

        return true;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i].TrackingCode == trackingCode)
            {
                for (int j = i; j < count - 1; j++)
                {
                    shipments[j] = shipments[j + 1];
                }

                shipments[count - 1] = null;
                count--;

                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine("Center: " + CenterName);

        Console.WriteLine("Driver: " + CenterDriver.FullName);

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine("\n------------------");

            
            shipments[i].PrintShipment();
        }
    }
}

static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();
    }
}


sealed class CompletedShipment : Shipment
{
    public CompletedShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination
    ) : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
}




#endregion