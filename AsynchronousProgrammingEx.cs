public class AsynchronousProgrammingEx{
    
    // Demonstration of Synchronous Programming
    public static void getData(){
        Console.WriteLine("Starting...");

        Thread.Sleep(2000);

        Console.WriteLine("Data received");

        Console.WriteLine("Finished");

    }
}