public class Button{
    
    // Event is a way for one class to notify other classes when something happen  
    // Declare a event 
    public event Action OnClick;

    public void Click(){
        Console.WriteLine("Button Clicked");
        // Raise event 
        OnClick?.Invoke();
    }
}

