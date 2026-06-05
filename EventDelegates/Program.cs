using System;

namespace EventDelegates
{
    public delegate void Notify(string message);
    public class Button
    {
        public event Notify? OnClick;
        public void Click()
        {
            Console.WriteLine("Button clicked!");
            OnClick?.Invoke("Button clicked!");

        }
        public event EventHandler<EventArgs>? OnClickEventHandler;
        public void ClickWithEventHandler()
        {
            Console.WriteLine("Button clicked with EventHandler!");
            OnClickEventHandler?.Invoke(this, EventArgs.Empty);
        }
    }


    class Program
    {
        static void ShowMessage(string message)
        {
            Console.WriteLine("Button was clicked! Event handler executed.");
        }
        static void LogMessage(string message) { Console.WriteLine("Button click logged."); }
        static void MessageHandler(string message) { Console.WriteLine("Another handler executed."); }
        static void MessageRemove(string message ) { Console.WriteLine("Handler Message removed."); }
        static void Main(string[] args)
        { 
          Button button = new Button();            
            button.OnClick += ShowMessage;
            button.OnClick += LogMessage;
            button.OnClick += MessageHandler;
            button.OnClick += MessageRemove;
        button.Click();
            Console.WriteLine("Removing MessageHandler...");
            button.OnClick -= MessageRemove;

            button.OnClickEventHandler+= (sender, e) => Console.WriteLine("EventHandler invoked!");
            button.ClickWithEventHandler();
            button.OnClickEventHandler +=(Send, e1)=> Console.WriteLine("Dual EventHandler Completed!");
            button.ClickWithEventHandler();
          
            button.ClickWithEventHandler();

        }
    }
}