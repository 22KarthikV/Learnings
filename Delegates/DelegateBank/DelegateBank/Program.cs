namespace DelegateBank
{
    //Notification Mechanism 
    //On deposit or withdraw the client has to be notified by Either SMS EMAIL etc, only if the client is interested to receive the notifications , the client has to choose which methods he wants

    internal class Program
    {
        static void Main(string[] args)
        {
            Account acc1 = new Account();
            acc1.Notify += Notification.SendMail;//client code ,opted for mail service
            acc1.Notify += Notification.SendSMS;
            acc1.Notify -= Notification.SendSMS;
            acc1.Notify += Notification.SendWhatsApp; //client code, opted for whatsapp service
            // acc1.Notify("your account added 99999999999999999 "); --> restricted by event
            acc1.Deposit(5000);
            Console.WriteLine(acc1.Balance);
            acc1.Withdraw(1000);
            Console.WriteLine(acc1.Balance);

            Account acc2 = new Account();
            acc2.Notify += Notification.SendMail;//client code ,opted for mail service
            acc2.Notify += Notification.SendSMS;
            acc2.Deposit(10000);
            Console.WriteLine(acc2.Balance);
            acc2.Withdraw(2000);
            Console.WriteLine(acc2.Balance);
        }
    }

    // delegate declaration  
    public delegate void NotifyDelegate(string msg);

    class Account
    {
        public int Balance { get; private set; }
        public event NotifyDelegate Notify = null; //event restricts the delegate object to raise an event outside the class.
        public void Deposit(int amount)
        {
            Balance += amount;
            //Notification.SendMail($"Your account has been credited {amount}");
            if (Notify != null)
                Notify($"Your account has been credited {amount}");
        }

        public void Withdraw(int amount)
        {
            Balance -= amount;
            // Notification.SendMail($"Your account has been debited {amount}");
            if (Notify != null)
                Notify($"Your account has been debited {amount}");
        }

    }

    class Notification
    {
        public static void SendMail(string msg)
        {
            //SmtpClient smtpClient = new SmtpClient();
            //MailMessage msg = new MailMessage();
            ////msg.From = "";
            //smtpClient.Send(msg);
            Console.WriteLine("Email : " + msg);
        }

        public static void SendSMS(string msg)
        {
            //SmtpClient smtpClient = new SmtpClient();
            //MailMessage msg = new MailMessage();
            ////msg.From = "";
            //smtpClient.Send(msg);
            Console.WriteLine("SMS : " + msg);
        }

        public static void SendWhatsApp(string msg)
        {
            //SmtpClient smtpClient = new SmtpClient();
            //MailMessage msg = new MailMessage();
            ////msg.From = "";
            //smtpClient.Send(msg);
            Console.WriteLine("WhatsApp : " + msg);
        }
    }



}
