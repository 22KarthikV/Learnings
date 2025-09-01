using System;

namespace DelegateLab1Ex2
{
    // Step 1 and 2: Create Button class with ButtonClicked delegate
    public class Button
    {
        // Define the delegate
        public delegate void ButtonClickedDelegate();

        // Create an event using the delegate
        public event ButtonClickedDelegate ButtonClicked;

        // Step 3: Click method that raises the event
        public void Click()
        {
            // Invoke the delegate if it has subscribers
            ButtonClicked?.Invoke();
        }
    }

    // Step 4: Create Form class
    public class Form
    {
        private Button button;

        public Form()
        {
            button = new Button();
        }

        // Step 5: SubscribeToButtonClick method
        public void SubscribeToButtonClick()
        {
            // Add an anonymous method to the ButtonClicked delegate
            button.ButtonClicked += delegate
            {
                Console.WriteLine("Button was clicked!");
            };
        }

        // Step 6: Create a button click event handler
        public void ButtonClickEventHandler()
        {
            Console.WriteLine("Simulating button click...");
            button.Click();
        }

        // Step 7: Method to demonstrate the functionality
        public void Run()
        {
            SubscribeToButtonClick();
            ButtonClickEventHandler();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Form form = new Form();
            form.Run();
        }
    }
}
