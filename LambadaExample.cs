public class LambadaExample{
    
    // Normal Method 
    public static int add(int a, int b){
        return a + b;
    }

    // Lambada Function 
    public Func<int, int, int> Addition = (a, b) => a + b;

    // 2nd Lambada Expression 
    public Func<string, int> getLength = str => str.Length;

}