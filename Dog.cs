public class Dog : IAnimal{
    public void Speak(){
        Console.WriteLine("Dog is barking");
    }

    public void Move(){
        Console.WriteLine("Dog is running");
    }
}