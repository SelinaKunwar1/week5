namespace week5;

public class vehicle
{
    public string Brand { get; set; }
    public int Speed { get; set; }

    public void Start() => Console.WriteLine($"{Brand} started.");
    public void Stop() => Console.WriteLine($"{Brand} stopped.");

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}, Speed: {Speed}");
    }
} 
