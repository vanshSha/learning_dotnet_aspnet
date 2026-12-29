public class DelegateExample {

    /*delegate allows you to store a method in a variable
    and call that method through the variable*/
    
    // Declare a delegate
    delegate void MyDelegate();

     // 2nd Method 
     delegate int Calculate(int a, int b);

    // Normal Method 
        static void NormalMethod(){
        Console.WriteLine("This is a normal method");
      }

    // Calculate Method 
    static int CalculateMethod(int a, int b){
        return a + b;
    }   

    // Create a method that takes a delegate as a parameter
    public static void ExecuteDelegate(){
        // Create Delegate Object
        MyDelegate nyDe = NormalMethod;
        // then call the method through delegate object
        nyDe();
    }

    public static void ExecuteCalculateDelegate(){
        // Create Delegate Object
        Calculate cal = CalculateMethod;
        // then call the method through delegate object
        int result = cal(10, 20);
        Console.WriteLine("The sum of two numbers is: " + result);
    }


}

