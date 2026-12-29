public class ConditionalStatement{

    public static void Vote(int n){
        if(n>=18){
            Console.WriteLine("You are eligible to vote");
        }
        else{
            Console.WriteLine("You are not eligible to vote");
        }
    }

       public static void Marks(int marks){
        if(marks>= 90){
            Console.WriteLine("You have scored distinction");
        }else if(marks>= 75 && marks<90){
            Console.WriteLine("You have scored first class");
        }else if(marks>= 60 && marks<75){
            Console.WriteLine("You have scored second class");
        }else if(marks>= 40 && marks<60){
            Console.WriteLine("You have scored third class");
        }else{
            Console.WriteLine("You have failed");   
        }
    }

    // Switch Case Statement 

    public static void Day(int day){
        switch (day){
            case 1:
            Console.WriteLine("Monday");
            break;
            case 2:
            Console.WriteLine("Tuesday");
            break;
            case 3:
            Console.WriteLine("Wednesday");
            break;
            case 4:
            Console.WriteLine("Thursday");
            break;
            case 5:
            Console.WriteLine("Friday");
            break;
            case 6:
            Console.WriteLine("Saturday");
            break;
            case 7:
            Console.WriteLine("Sunday");
            break;
            default:
            Console.WriteLine("Invalid Day");
            break;
        }
    }

    
}