public class Practice {
    public static void Main(String[] args){
        // int a = 9;
        // int b = 10; 
        // Console.Write(a);
        // Console.Write(b);
        //EmployeeDataType.employeeDetails();
        //ConditionalStatement.Marks(20);
        //ConditionalStatement.Day(5);

        // LoopsPractice.ForLoop(5);
        // LoopsPractice.WhileLoop(5);
        // LoopsPractice.DoWhileLoop(5);

        // DoubtQuestion.ReceiveSalary();
        // Dog dog = new Dog();
        // dog.Speak();
        // dog.Move();

    //    Test<int> test = new Test<int>();
    //    test.value = 10;
    //    test.Display();

    //    Test<string> test1 = new Test<string>();
    //    test1.value = "Hello";
    //    test1.Display();

    //    DoubtQuestion.execute<int>(100);
    //    DoubtQuestion.execute<string>("Hello");
    //    DoubtQuestion.execute<double>(10.5);

        // Execution of Delegate 
        DelegateExample.ExecuteCalculateDelegate();
        

        // Here I am executing the event example from Button.cs
        Button button = new Button();
        // Subscribe to the event
        button.OnClick += () => {
            Console.WriteLine("Event received!");
        };
        // Execute the event by clicking the button
        button.Click();

        // Lambada 
        LambadaExample le = new LambadaExample();
        // int result = le.Addition(12, 3);
        // Console.WriteLine(result);

        // int length = le.getLength("Hello");
        // Console.WriteLine("String length "+ length);


        // Here I will demonstrate the example of 

    }

}