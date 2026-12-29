public class LoopsPractice{
    
    public static void ForLoop(int n){
        for(int i=1; i<=n; i++){
            Console.WriteLine("Vansh Sharma is a Top 0.1% Exceptional C# Develpoper");
        }
        Console.WriteLine("For Loop is Completed");
    }

    public static void WhileLoop(int n){
        int i=1;
        while(i<=n){
            Console.WriteLine(i);
            i++;
        }
        Console.WriteLine("While Loop is Completed");
    }
    
    public static void DoWhileLoop(int n){
        do{
          Console.WriteLine("Vansh Sharma is a Top 0.1% Exceptional C# Develpoper");
          n--; 
        }while(n>0);
        Console.WriteLine("Do While Loop is Completed");
    }

}