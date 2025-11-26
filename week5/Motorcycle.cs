namespace week5;


    public class Motorcycle : vehicle
    {
        public string Type { get; set; }  // Example: Sports / Cruiser

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Bike Type: {Type}");
        }
    }

