namespace week5;

class Program
{
    static void Main(string[] args)
    {
        //Task-1 Encapsulation
        BankAccount acc = new BankAccount("ACC123", 5000);

        Console.WriteLine($"Account Number: {acc.AccountNumber}");

        acc.Deposit(1000);
        acc.Withdraw(1500);

        Console.WriteLine($"Remaining Balance: {acc.Balance}");
        
        
        //Task-2  Inheritance(overriding)
        Car car = new Car
        {
            Brand = "Toyota",
            Speed = 120,
            Seats = 5
        };

        Motorcycle bike = new Motorcycle
        {
            Brand = "Yamaha",
            Speed = 150,
            Type = "Sports"
        };

        Console.WriteLine("== CAR DETAILS ==");
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine("\n== MOTORCYCLE DETAILS ==");
        bike.Start();
        bike.DisplayInfo();
        bike.Stop();
        
        
        //Task-3  Polymorphism( method overloading)
        Printer p = new Printer();

        p.Print("Hello World");
        p.Print(100);
        p.Print("Repeat this", 3);
        
        
        //Task-3  Polymorphism( method overriding)
        NepaliTeacher nt = new NepaliTeacher();
        EnglishTeacher et = new EnglishTeacher();

        Console.WriteLine("== Nepali Teacher ==");
        nt.Teaching();
        nt.SalaryInfo();

        Console.WriteLine("\n== English Teacher ==");
        et.Teaching();
        et.SalaryInfo();
        
        //Task-4 Abstraction
        VehicleAbs carabs = new CarAbs();
        VehicleAbs bikeabs = new BikeAbs();

        Console.WriteLine("== CAR ==");
        carabs.Display();
        carabs.StartEngine();
        carabs.StopEngine();

        Console.WriteLine("\n== BIKE ==");
        bikeabs.Display();
        bikeabs.StartEngine();
        bikeabs.StopEngine();
        
        //Task-5 OOP Electronic Store
        ElectronicsStore store = new ElectronicsStore();

        Laptop laptop = new Laptop("Dell", 120000);
        Smartphone phone = new Smartphone("iPhone", 150000);

        store.AddDevice(laptop);
        store.AddDevice(phone);

        store.ShowAllDeviceDetails();
    }
}




    
        
