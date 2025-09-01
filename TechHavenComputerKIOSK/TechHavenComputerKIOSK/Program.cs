using System;
using System.Collections.Generic;
using System.Linq;

namespace TechHavenComputerKIOSK
{
    #region Enums

    /// <summary>
    /// Represents the type of computer.
    /// </summary>
    public enum ComputerType
    {
        Desktop,
        Laptop
    }

    /// <summary>
    /// Represents the status of an order.
    /// </summary>
    public enum OrderStatus
    {
        Pending,
        Delivered
    }

    /// <summary>
    /// Represents the type of CPU.
    /// </summary>
    public enum CPUType
    {
        Intel,
        AMD,
        ARM
    }

    /// <summary>
    /// Represents the type of graphics card.
    /// </summary>
    public enum GraphicsCardType
    {
        NVIDIA,
        AMD,
        Intel
    }

    #endregion

    #region Exceptions

    /// <summary>
    /// Base exception for TechHaven Computer Emporium.
    /// </summary>
    public class TechHavenException : ApplicationException
    {
        public TechHavenException(string message) : base(message) { }
        public TechHavenException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Exception for inventory-related errors.
    /// </summary>
    public class InventoryException : TechHavenException
    {
        public InventoryException(string message) : base(message) { }
        public InventoryException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Exception for order-related errors.
    /// </summary>
    public class OrderException : TechHavenException
    {
        public OrderException(string message) : base(message) { }
        public OrderException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Exception for authentication-related errors.
    /// </summary>
    public class AuthenticationException : TechHavenException
    {
        public AuthenticationException(string message) : base(message) { }
        public AuthenticationException(string message, Exception innerException) : base(message, innerException) { }
    }

    #endregion

    #region Interfaces

    /// <summary>
    /// Interface for objects that can be searched in the inventory.
    /// </summary>
    public interface ISearchable
    {
        string GetSpecifications();
    }

    /// <summary>
    /// Interface for objects that can be ordered by customers.
    /// </summary>
    public interface IOrderable
    {
        int ComputerId { get; set; }
        decimal Price { get; set; }
    }

    /// <summary>
    /// Interface for authentication functionality.
    /// </summary>
    public interface IAuthentication
    {
        bool Authenticate(string password);
    }

    #endregion

    #region Models

    /// <summary>
    /// Represents the base class for all computers in the inventory.
    /// </summary>
    public abstract class Computer : ISearchable, IOrderable
    {
        public int ComputerId { get; set; }
        public ComputerType Type { get; set; }
        public double CPUSpeed { get; set; }
        public CPUType CPUType { get; set; }
        public int HardDiskCapacity { get; set; }
        public GraphicsCardType GraphicsCard { get; set; }
        public decimal Price { get; set; }

        public abstract string GetSpecifications();
    }

    /// <summary>
    /// Represents a desktop computer in the inventory.
    /// </summary>
    public class Desktop : Computer
    {
        public int MonitorSize { get; set; }

        public override string GetSpecifications()
        {
            return $"Desktop - CPU: {CPUType} {CPUSpeed}GHz, HDD: {HardDiskCapacity}GB, Graphics: {GraphicsCard}, Monitor: {MonitorSize}\", Price: ${Price}";
        }
    }

    /// <summary>
    /// Represents a laptop computer in the inventory.
    /// </summary>
    public class Laptop : Computer
    {
        public double Weight { get; set; }
        public int BatteryDuration { get; set; }

        public override string GetSpecifications()
        {
            return $"Laptop - CPU: {CPUType} {CPUSpeed}GHz, HDD: {HardDiskCapacity}GB, Graphics: {GraphicsCard}, Weight: {Weight}kg, Battery: {BatteryDuration}hrs, Price: ${Price}";
        }
    }

    /// <summary>
    /// Represents a customer in the system.
    /// </summary>
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string ShippingAddress { get; set; }
    }

    /// <summary>
    /// Represents an admin user in the system.
    /// </summary>
    public class Admin : IAuthentication
    {
        public int AdminId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        private string Password { get; set; }

        public bool Authenticate(string password)
        {
            return Password == password;
        }

        public void SetPassword(string password)
        {
            Password = password;
        }
    }

    /// <summary>
    /// Represents an order in the system.
    /// </summary>
    public class Order
    {
        public int OrderId { get; set; }
        public Customer Customer { get; set; }
        public Computer OrderedComputer { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime OrderDate { get; set; }
    }

    #endregion

    #region Services

    /// <summary>
    /// Manages the inventory of computers in the TechHaven Computer Emporium.
    /// </summary>
    public class InventoryService
    {
        private List<Computer> _inventory;

        public InventoryService()
        {
            _inventory = new List<Computer>();
        }

        /// <summary>
        /// Adds a new computer to the inventory.
        /// </summary>
        /// <param name="computer">The computer to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when the computer is null.</exception>
        /// <exception cref="InventoryException">Thrown when a computer with the same ID already exists.</exception>
        public void AddComputer(Computer computer)
        {
            if (computer == null)
                throw new ArgumentNullException(nameof(computer), "Computer cannot be null.");

            if (_inventory.Any(c => c.ComputerId == computer.ComputerId))
                throw new InventoryException($"A computer with ID {computer.ComputerId} already exists in the inventory.");

            _inventory.Add(computer);
        }

        /// <summary>
        /// Retrieves a computer from the inventory by its ID.
        /// </summary>
        /// <param name="computerId">The ID of the computer to retrieve.</param>
        /// <returns>The computer with the specified ID.</returns>
        /// <exception cref="InventoryException">Thrown when no computer with the specified ID is found.</exception>
        public Computer GetComputerById(int computerId)
        {
            var computer = _inventory.FirstOrDefault(c => c.ComputerId == computerId);
            if (computer == null)
                throw new InventoryException($"No computer found with ID {computerId}.");

            return computer;
        }

        /// <summary>
        /// Searches for computers based on specified criteria.
        /// </summary>
        /// <param name="searchCriteria">A function defining the search criteria.</param>
        /// <returns>A list of computers matching the criteria.</returns>
        public List<Computer> SearchComputers(Func<Computer, bool> searchCriteria)
        {
            return _inventory.Where(searchCriteria).ToList();
        }
    }

    /// <summary>
    /// Manages customer-related operations in the TechHaven Computer Emporium.
    /// </summary>
    public class CustomerService
    {
        private List<Customer> _customers;

        public CustomerService()
        {
            _customers = new List<Customer>();
        }

        /// <summary>
        /// Creates a new customer in the system.
        /// </summary>
        /// <param name="customer">The customer to create.</param>
        /// <exception cref="ArgumentNullException">Thrown when the customer is null.</exception>
        /// <exception cref="TechHavenException">Thrown when a customer with the same ID already exists.</exception>
        public void CreateCustomer(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer), "Customer cannot be null.");

            if (_customers.Any(c => c.CustomerId == customer.CustomerId))
                throw new TechHavenException($"A customer with ID {customer.CustomerId} already exists.");

            _customers.Add(customer);
        }

        /// <summary>
        /// Retrieves a customer by their ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer to retrieve.</param>
        /// <returns>The customer with the specified ID.</returns>
        /// <exception cref="TechHavenException">Thrown when no customer with the specified ID is found.</exception>
        public Customer GetCustomerById(int customerId)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == customerId);
            if (customer == null)
                throw new TechHavenException($"No customer found with ID {customerId}.");

            return customer;
        }
    }

    /// <summary>
    /// Manages order-related operations in the TechHaven Computer Emporium.
    /// </summary>
    public class OrderService
    {
        private List<Order> _orders;
        private readonly InventoryService _inventoryService;
        private readonly CustomerService _customerService;

        public OrderService(InventoryService inventoryService, CustomerService customerService)
        {
            _orders = new List<Order>();
            _inventoryService = inventoryService;
            _customerService = customerService;
        }

        /// <summary>
        /// Places a new order in the system.
        /// </summary>
        /// <param name="customerId">The ID of the customer placing the order.</param>
        /// <param name="computerId">The ID of the computer being ordered.</param>
        /// <returns>The created order.</returns>
        /// <exception cref="OrderException">Thrown when the order cannot be placed.</exception>
        public Order PlaceOrder(int customerId, int computerId)
        {
            try
            {
                var customer = _customerService.GetCustomerById(customerId);
                var computer = _inventoryService.GetComputerById(computerId);

                var order = new Order
                {
                    OrderId = _orders.Count + 1,
                    Customer = customer,
                    OrderedComputer = computer,
                    Status = OrderStatus.Pending,
                    OrderDate = DateTime.Now
                };

                _orders.Add(order);
                return order;
            }
            catch (TechHavenException ex)
            {
                throw new OrderException("Failed to place order.", ex);
            }
        }

        /// <summary>
        /// Processes all pending orders.
        /// </summary>
        /// <returns>The number of orders processed.</returns>
        public int ProcessPendingOrders()
        {
            int processedCount = 0;
            foreach (var order in _orders.Where(o => o.Status == OrderStatus.Pending))
            {
                order.Status = OrderStatus.Delivered;
                processedCount++;
            }
            return processedCount;
        }
    }

    /// <summary>
    /// Manages admin-related operations in the TechHaven Computer Emporium.
    /// </summary>
    public class AdminService
    {
        private List<Admin> _admins;

        public AdminService()
        {
            _admins = new List<Admin>();
        }

        /// <summary>
        /// Authenticates an admin user.
        /// </summary>
        /// <param name="adminId">The ID of the admin to authenticate.</param>
        /// <param name="password">The password for authentication.</param>
        /// <returns>True if authentication is successful, false otherwise.</returns>
        /// <exception cref="AuthenticationException">Thrown when authentication fails.</exception>
        public bool AuthenticateAdmin(int adminId, string password)
        {
            var admin = _admins.FirstOrDefault(a => a.AdminId == adminId);
            if (admin == null)
                throw new AuthenticationException("Admin not found.");

            if (!admin.Authenticate(password))
                throw new AuthenticationException("Invalid password.");

            return true;
        }

        /// <summary>
        /// Adds a new admin to the system.
        /// </summary>
        /// <param name="admin">The admin to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when the admin is null.</exception>
        /// <exception cref="TechHavenException">Thrown when an admin with the same ID already exists.</exception>
        public void AddAdmin(Admin admin)
        {
            if (admin == null)
                throw new ArgumentNullException(nameof(admin), "Admin cannot be null.");

            if (_admins.Any(a => a.AdminId == admin.AdminId))
                throw new TechHavenException($"An admin with ID {admin.AdminId} already exists.");

            _admins.Add(admin);
        }
    }

    #endregion

    #region UI

    /// <summary>
    /// Handles the console user interface for the TechHaven Computer Emporium.
    /// </summary>
    public class ConsoleUI
    {
        private readonly InventoryService _inventoryService;
        private readonly CustomerService _customerService;
        private readonly OrderService _orderService;
        private readonly AdminService _adminService;

        public ConsoleUI(InventoryService inventoryService, CustomerService customerService, OrderService orderService, AdminService adminService)
        {
            _inventoryService = inventoryService;
            _customerService = customerService;
            _orderService = orderService;
            _adminService = adminService;
        }

        /// <summary>
        /// Runs the main application loop.
        /// </summary>
        public void Run()
        {
            while (true)
            {
                DisplayMainMenu();
                var choice = Console.ReadLine().ToLower();

                switch (choice)
                {
                    case "a":
                        AdminLogin();
                        break;
                    case "n":
                        CreateNewCustomer();
                        break;
                    case "e":
                        ExistingCustomerLogin();
                        break;
                    case "s":
                        SearchComputers();
                        break;
                    case "x":
                        Console.WriteLine("Thank you for using TechHaven Computer Emporium. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        private void DisplayMainMenu()
        {
            Console.WriteLine("=============================================================================");
            Console.WriteLine("Welcome to TechHaven Computer Emporium");
            Console.WriteLine("=============================================================================");
            Console.WriteLine("MAIN MENU");
            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.WriteLine("a - Admin Login");
            Console.WriteLine("n - Create a new Customer");
            Console.WriteLine("e - Existing Customer Login");
            Console.WriteLine("s - Search");
            Console.WriteLine("x - Quit");
            Console.Write("Please enter your option: ");
        }

        private void AdminLogin()
        {
            Console.Write("Enter Login Id: ");
            if (!int.TryParse(Console.ReadLine(), out int adminId))
            {
                Console.WriteLine("Invalid admin ID. Please enter a number.");
                return;
            }

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            try
            {
                if (_adminService.AuthenticateAdmin(adminId, password))
                {
                    Console.WriteLine("Admin Authenticated...");
                    AdminMenu();
                }
            }
            catch (AuthenticationException ex)
            {
                Console.WriteLine($"Authentication failed: {ex.Message}");
            }
        }

        private void AdminMenu()
        {
            while (true)
            {
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.WriteLine("ADMIN MENU");
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.WriteLine("c - Create a new Computer");
                Console.WriteLine("p - Process pending Orders");
                Console.WriteLine("x - Back to Main Menu");
                Console.Write("Please enter your option: ");

                var choice = Console.ReadLine().ToLower();

                switch (choice)
                {
                    case "c":
                        CreateNewComputer();
                        break;
                    case "p":
                        ProcessPendingOrders();
                        break;
                    case "x":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        private void CreateNewComputer()
        {
            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.WriteLine("CUSTOMIZE YOUR COMPUTER MENU");
            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.WriteLine("l - Create a new Laptop");
            Console.WriteLine("d - Create a new Desktop");
            Console.WriteLine("b - Back to Admin Menu");
            Console.Write("Please enter your option: ");

            var choice = Console.ReadLine().ToLower();

            switch (choice)
            {
                case "l":
                    CreateNewLaptop();
                    break;
                case "d":
                    CreateNewDesktop();
                    break;
                case "b":
                    return;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }

        private void CreateNewLaptop()
        {
            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.WriteLine("CREATE NEW LAPTOP");
            Console.WriteLine("-----------------------------------------------------------------------------");

            var laptop = new Laptop();
            laptop.Type = ComputerType.Laptop;

            Console.Write("Enter CPU speed (in GHz): ");
            laptop.CPUSpeed = double.Parse(Console.ReadLine());

            Console.Write("Enter CPU Type (Intel/AMD/ARM): ");
            laptop.CPUType = Enum.Parse<CPUType>(Console.ReadLine(), true);

            Console.Write("Enter Graphics Card (NVIDIA/AMD/Intel): ");
            laptop.GraphicsCard = Enum.Parse<GraphicsCardType>(Console.ReadLine(), true);

            Console.Write("Enter Hard Disk Capacity (in GB): ");
            laptop.HardDiskCapacity = int.Parse(Console.ReadLine());

            Console.Write("Enter price (in $): ");
            laptop.Price = decimal.Parse(Console.ReadLine());

            Console.Write("Enter laptop weight (in kg): ");
            laptop.Weight = double.Parse(Console.ReadLine());

            Console.Write("Enter duration of battery (in hours): ");
            laptop.BatteryDuration = int.Parse(Console.ReadLine());

            try
            {
                _inventoryService.AddComputer(laptop);
                Console.WriteLine("Laptop Computer has been successfully added");
            }
            catch (InventoryException ex)
            {
                Console.WriteLine($"Failed to add laptop: {ex.Message}");
            }
        }

        private void CreateNewDesktop()
        {
            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.WriteLine("CREATE NEW DESKTOP");
            Console.WriteLine("-----------------------------------------------------------------------------");

            var desktop = new Desktop();
            desktop.Type = ComputerType.Desktop;

            Console.Write("Enter CPU speed (in GHz): ");
            desktop.CPUSpeed = double.Parse(Console.ReadLine());

            Console.Write("Enter CPU Type (Intel/AMD/ARM): ");
            desktop.CPUType = Enum.Parse<CPUType>(Console.ReadLine(), true);

            Console.Write("Enter Graphics Card (NVIDIA/AMD/Intel): ");
            desktop.GraphicsCard = Enum.Parse<GraphicsCardType>(Console.ReadLine(), true);

            Console.Write("Enter Hard Disk Capacity (in GB): ");
            desktop.HardDiskCapacity = int.Parse(Console.ReadLine());

            Console.Write("Enter price (in $): ");
            desktop.Price = decimal.Parse(Console.ReadLine());

            Console.Write("Enter monitor size (in inches): ");
            desktop.MonitorSize = int.Parse(Console.ReadLine());

            try
            {
                _inventoryService.AddComputer(desktop);
                Console.WriteLine("Desktop Computer has been successfully added");
            }
            catch (InventoryException ex)
            {
                Console.WriteLine($"Failed to add desktop: {ex.Message}");
            }
        }

        private void ProcessPendingOrders()
        {
            int processedCount = _orderService.ProcessPendingOrders();
            Console.WriteLine($"Processed {processedCount} pending orders.");
        }

        private void CreateNewCustomer()
        {
            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.WriteLine("CREATE NEW CUSTOMER");
            Console.WriteLine("-----------------------------------------------------------------------------");

            var customer = new Customer();

            Console.Write("Enter customer name: ");
            customer.Name = Console.ReadLine();

            Console.Write("Enter customer age: ");
            customer.Age = int.Parse(Console.ReadLine());

            Console.Write("Enter customer gender: ");
            customer.Gender = Console.ReadLine();

            Console.Write("Enter shipping address: ");
            customer.ShippingAddress = Console.ReadLine();

            try
            {
                _customerService.CreateCustomer(customer);
                Console.WriteLine($"Customer created successfully. Your customer ID is: {customer.CustomerId}");
            }
            catch (TechHavenException ex)
            {
                Console.WriteLine($"Failed to create customer: {ex.Message}");
            }
        }

        private void ExistingCustomerLogin()
        {
            Console.Write("Enter your customer ID: ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("Invalid customer ID. Please enter a number.");
                return;
            }

            try
            {
                var customer = _customerService.GetCustomerById(customerId);
                Console.WriteLine($"Welcome back, {customer.Name}!");
                CustomerMenu(customer);
            }
            catch (TechHavenException ex)
            {
                Console.WriteLine($"Login failed: {ex.Message}");
            }
        }

        private void CustomerMenu(Customer customer)
        {
            while (true)
            {
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.WriteLine("CUSTOMER MENU");
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.WriteLine("s - Search Computers");
                Console.WriteLine("o - Place Order");
                Console.WriteLine("x - Back to Main Menu");
                Console.Write("Please enter your option: ");

                var choice = Console.ReadLine().ToLower();

                switch (choice)
                {
                    case "s":
                        SearchComputers();
                        break;
                    case "o":
                        PlaceOrder(customer);
                        break;
                    case "x":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        private void SearchComputers()
        {
            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.WriteLine("SEARCH COMPUTERS");
            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.WriteLine("l - Laptop");
            Console.WriteLine("d - Desktop");
            Console.Write("Please enter your option: ");

            var computerType = Console.ReadLine().ToLower();

            Console.WriteLine("Choose the characteristics you would like to consider");
            Console.WriteLine("s - CPU speed");
            Console.WriteLine("t - CPU type");
            Console.WriteLine("g - Graphics Card");
            Console.WriteLine("h - Hard Disk Capacity");
            Console.WriteLine("p - Price");
            if (computerType == "l")
            {
                Console.WriteLine("w - Weight");
                Console.WriteLine("b - Battery Duration");
            }
            Console.Write("Please enter your option: ");

            var searchOption = Console.ReadLine().ToLower();

            List<Computer> searchResults = new List<Computer>();

            switch (searchOption)
            {
                case "s":
                    Console.Write("Enter minimum CPU speed (in GHz): ");
                    double minSpeed = double.Parse(Console.ReadLine());
                    searchResults = _inventoryService.SearchComputers(c => c.CPUSpeed >= minSpeed && c.Type.ToString().ToLower().StartsWith(computerType));
                    break;
                case "p":
                    Console.Write("Enter maximum price: ");
                    decimal maxPrice = decimal.Parse(Console.ReadLine());
                    searchResults = _inventoryService.SearchComputers(c => c.Price <= maxPrice && c.Type.ToString().ToLower().StartsWith(computerType));
                    break;
                // Add more search options here
                default:
                    Console.WriteLine("Invalid search option.");
                    return;
            }

            DisplaySearchResults(searchResults);
        }

        private void DisplaySearchResults(List<Computer> computers)
        {
            Console.WriteLine("Search Results:");
            Console.WriteLine("-----------------------------------------------------------------------------");
            foreach (var computer in computers)
            {
                Console.WriteLine(computer.GetSpecifications());
            }
            Console.WriteLine("-----------------------------------------------------------------------------");
        }

        private void PlaceOrder(Customer customer)
        {
            Console.Write("Please enter the product ID you wish to order: ");
            if (!int.TryParse(Console.ReadLine(), out int computerId))
            {
                Console.WriteLine("Invalid product ID. Please enter a number.");
                return;
            }

            try
            {
                var order = _orderService.PlaceOrder(customer.CustomerId, computerId);
                Console.WriteLine("=============================================================================");
                Console.WriteLine("ORDER CONFIRMATION");
                Console.WriteLine("=============================================================================");
                Console.WriteLine($"Order Id : {order.OrderId}");
                Console.WriteLine($"Customer Id : {order.Customer.CustomerId}");
                Console.WriteLine($"Customer Name : {order.Customer.Name}");
                Console.WriteLine($"Shipping Address : {order.Customer.ShippingAddress}");
                Console.WriteLine($"Order Status : {order.Status}");
                Console.WriteLine("Ordered Computer Information");
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.WriteLine(order.OrderedComputer.GetSpecifications());
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.WriteLine("Thank you for placing the order with us.");
                Console.WriteLine("The ordered product will be sent to the above Shipping Address within 48 hours");
                Console.WriteLine("We request a Cash On Delivery on receipt of the consignment");
                Console.WriteLine("-----------------------------------------------------------------------------");
            }
            catch (OrderException ex)
            {
                Console.WriteLine($"Failed to place order: {ex.Message}");
            }
        }
    }

    #endregion

    #region Program

    /// <summary>
    /// The main entry point for the TechHaven Computer Emporium application.
    /// </summary>
    public class Program
    {
        static void Main(string[] args)
        {
            var inventoryService = new InventoryService();
            var customerService = new CustomerService();
            var adminService = new AdminService();
            var orderService = new OrderService(inventoryService, customerService);

            var consoleUI = new ConsoleUI(inventoryService, customerService, orderService, adminService);

            // Add some sample data
            AddSampleData(inventoryService, customerService, adminService);

            consoleUI.Run();
        }

        /// <summary>
        /// Adds sample data to the system for demonstration purposes.
        /// </summary>
        static void AddSampleData(InventoryService inventoryService, CustomerService customerService, AdminService adminService)
        {
            try
            {
                // Add sample computers
                inventoryService.AddComputer(new Laptop
                {
                    ComputerId = 1,
                    Type = ComputerType.Laptop,
                    CPUSpeed = 3.2,
                    CPUType = CPUType.Intel,
                    HardDiskCapacity = 512,
                    GraphicsCard = GraphicsCardType.NVIDIA,
                    Price = 1200,
                    Weight = 2.1,
                    BatteryDuration = 8
                });

                inventoryService.AddComputer(new Desktop
                {
                    ComputerId = 2,
                    Type = ComputerType.Desktop,
                    CPUSpeed = 3.8,
                    CPUType = CPUType.AMD,
                    HardDiskCapacity = 1024,
                    GraphicsCard = GraphicsCardType.AMD,
                    Price = 1500,
                    MonitorSize = 27
                });

                // Add sample customers
                customerService.CreateCustomer(new Customer
                {
                    CustomerId = 1,
                    Name = "John Doe",
                    Age = 30,
                    Gender = "Male",
                    ShippingAddress = "123 Main St, Anytown, USA"
                });

                // Add sample admin
                var admin = new Admin
                {
                    AdminId = 1,
                    Name = "Admin User",
                    Age = 35,
                    Gender = "Female"
                };
                admin.SetPassword("admin123");
                adminService.AddAdmin(admin);

                Console.WriteLine("Sample data added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding sample data: {ex.Message}");
            }
        }
    }

    #endregion
}