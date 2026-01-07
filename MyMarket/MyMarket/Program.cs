using Microsoft.Data.SqlClient;
using System.Data;

namespace MyMarket
{
    internal class Program
    {
        private static string connectionString = "Server=.;Database=MyMarket;Integrated Security=true;TrustServerCertificate=true;";
        static SqlConnection connection = new SqlConnection(connectionString);

        static string UserName;
        static string Email;
        static int CurrentUserId = 0;
        static bool IsLoggedIn = false;

        static void Main(string[] args)
        {
            Console.WriteLine("My Market");
            HomeScreen();
        }

        public static void HomeScreen()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"------------- Home Screen ---------------");

                if (IsLoggedIn)
                {
                    Console.WriteLine($"Welcome {UserName}!");
                }

                Console.WriteLine("1- List of Product Categories");
                Console.WriteLine("2- List of Products");

                if (IsLoggedIn)
                {
                    Console.WriteLine("3- Search Products");
                    Console.WriteLine("4- My Shopping Cart");
                    Console.WriteLine("5- My Orders");
                    Console.WriteLine("6- My Profile");
                    Console.WriteLine("7- Logout");
                }
                else
                {
                    Console.WriteLine("------------------------------");
                    Console.WriteLine("3. Login");
                    Console.WriteLine("4. Registration");
                    Console.WriteLine("5. Exit");
                }

                Console.WriteLine();
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                if (!IsLoggedIn)
                {
                    switch (choice)
                    {
                        case "1":
                            GetProductCategories();
                            break;
                        case "2":
                            GetProducts();
                            break;
                        case "3":
                            LoginScreen();
                            break;
                        case "4":
                            RegisterScreen();
                            break;
                        case "5":
                            Environment.Exit(0);
                            break;
                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }
                else
                {
                    switch (choice)
                    {
                        case "1":
                            GetProductCategories();
                            break;
                        case "2":
                            GetProducts();
                            break;
                        case "3":
                            SearchProductsScreen();
                            break;
                        case "4":
                            ShoppingCartScreen();
                            break;
                        case "5":
                            MyOrdersScreen();
                            break;
                        case "6":
                            UserProfileScreen();
                            break;
                        case "7":
                            Logout();
                            break;
                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        private static void LoginScreen()
        {
            Console.Clear();
            Console.WriteLine("-------------- Login Screen ----------------");

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            try
            {
                string query = $"SELECT ID, FullName FROM [User] WHERE Email='{email}' AND Password='{password}'";
                SqlCommand cmd = new SqlCommand(query, connection);
                if (connection.State == ConnectionState.Open)
                    connection.Close();
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    CurrentUserId = (int)reader["ID"];
                    UserName = reader["FullName"].ToString();
                    IsLoggedIn = true;
                    Console.WriteLine($"\n Login successful! Welcome {UserName}!");
                }
                else
                {
                    Console.WriteLine("\n Invalid email or password!");
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public static void RegisterScreen()
        {
            Console.Clear();
            Console.WriteLine("-------------- Register Screen ----------------");

            string fullName;
            do
            {
                Console.Write("Enter Full Name: ");
                fullName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(fullName) || fullName.Trim().Length <= 2)
                {
                    Console.WriteLine("The name cannot be left blank and must have more than two characters.");
                }
                else
                {
                    UserName = fullName.Trim();
                    break;
                }
            } while (true);

            string email;
            do
            {
                Console.Write("Enter Email: ");
                email = Console.ReadLine();
                email = email?.Trim();

                if (string.IsNullOrWhiteSpace(email))
                {
                    Console.WriteLine("Email cannot be left blank");
                }
                else if (email.Length <= 4)
                {
                    Console.WriteLine("Email cannot be less than 4 characters long.");
                }
                else if (CheckEmail(email))
                {
                    Console.WriteLine("Email already exists.");
                }
                else
                {
                    Email = email;
                    break;
                }
            } while (true);

            string password;
            do
            {
                Console.Write("Enter Password: ");
                password = Console.ReadLine();
                password = password?.Trim();

                if (string.IsNullOrWhiteSpace(password) || password.Length <= 5)
                {
                    Console.WriteLine("Password cannot be left blank or less than six characters long.");
                }
                else
                {
                    break;
                }
            } while (true);

            string confirmPassword;
            do
            {
                Console.Write("Confirm Password: ");
                confirmPassword = Console.ReadLine();

                if (password != confirmPassword)
                {
                    Console.WriteLine("\n Passwords do not match!");
                }
                else
                {
                    break;
                }
            } while (true);

            if (Register(fullName, email, password))
            {
                Console.WriteLine("\nRegistration successful! You are now logged in.");

              
                IsLoggedIn = true;
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        public static bool CheckEmail(string email)
        {
            try
            {
                string checkEmail = $"SELECT COUNT(1) FROM [User] WHERE Email = '{email}'";
                SqlCommand check = new SqlCommand(checkEmail, connection);

                if (connection.State != ConnectionState.Open)
                    connection.Open();

                int emailExists = (int)check.ExecuteScalar();
                return emailExists > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking email: {ex.Message}");
                return false;
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public static bool Register(string fullName, string email, string password)
        {
            try
            {
                string insert = $"INSERT INTO [User] (FullName, Email, Password) OUTPUT INSERTED.ID VALUES ('{fullName}', '{email}', '{password}')";
                SqlCommand cmd = new SqlCommand(insert, connection);

                if (connection.State != ConnectionState.Open)
                    connection.Open();

                CurrentUserId = (int)cmd.ExecuteScalar();
                Email = email;
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Registration error: {ex.Message}");
                return false;
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public static void GetProductCategories()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("=== Product Categories ===");
                SqlCommand cmd = new SqlCommand("SELECT * FROM ProductCategory", connection);
                if (connection.State == ConnectionState.Open)
                    connection.Close();
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("ID\tName\t\tDescription");
                Console.WriteLine("================================================");

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["ID"]}\t{reader["Name"]}\t\t{reader["Description"]}");
                }
                reader.Close();

                if (IsLoggedIn)
                {
                    Console.WriteLine("\nEnter Category ID to view products (0 to go back): ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out int categoryId) && categoryId > 0)
                    {
                        GetProductsByCategory(categoryId);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public static void GetProductsByCategory(int categoryId)
        {
            try
            {
                Console.Clear();

              
                string categoryQuery = "SELECT Name FROM ProductCategory WHERE ID = @CategoryID";
                SqlCommand categoryCmd = new SqlCommand(categoryQuery, connection);
                categoryCmd.Parameters.AddWithValue("@CategoryID", categoryId);
                if (connection.State == ConnectionState.Open)
                    connection.Close();
                connection.Open();
                string categoryName = (string)categoryCmd.ExecuteScalar();

                Console.WriteLine($"=== Products in Category: {categoryName} ===");

                string query = "SELECT * FROM Product WHERE CategoryID = @CategoryID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@CategoryID", categoryId);

                SqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("ID\tName\t\t\tPrice\t\tStock");
                Console.WriteLine("==========================================================");

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["ID"]}\t{reader["Name"]}\t\t{reader["Price"]}\t\t{reader["StockQuantity"]}");
                }
                reader.Close();

                if (IsLoggedIn)
                {
                    Console.WriteLine("\nEnter Product ID to add to cart (0 to go back): ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out int productId) && productId > 0)
                    {
                        Console.Write("Enter quantity: ");
                        if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0)
                        {
                            AddToCart(productId, quantity);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public static void GetProducts()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("=== All Products ===");

                SqlCommand cmd = new SqlCommand("SELECT * FROM Product", connection);
                if (connection.State == ConnectionState.Open)
                    connection.Close();
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("ID\tName\t\t\tPrice\t\tStock");
                Console.WriteLine("==========================================================");

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["ID"]}\t{reader["Name"]}\t\t{reader["Price"]}\t\t{reader["StockQuantity"]}");
                }
                reader.Close();

                if (IsLoggedIn)
                {
                    Console.WriteLine("\nEnter Product ID to add to cart (0 to go back): ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out int productId) && productId > 0)
                    {
                        Console.Write("Enter quantity: ");
                        if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0)
                        {
                            AddToCart(productId, quantity);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

   
        public static void SearchProductsScreen()
        {
            Console.Clear();
            Console.WriteLine("-------------- Search Products ----------------");
            Console.WriteLine("Search by:");
            Console.WriteLine("1. Product Name");
            Console.WriteLine("2. Category");
            Console.WriteLine("3. Price Range");
            Console.WriteLine("4. Back to Main Menu");
            Console.Write("\nChoose: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    SearchByName();
                    break;
                case "2":
                    SearchByCategory();
                    break;
                case "3":
                    SearchByPriceRange();
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }

        public static void SearchByName()
        {
            Console.Clear();
            Console.WriteLine("=== Search by Product Name ===");
            Console.Write("Enter product name (or part of it): ");
            string searchTerm = Console.ReadLine();

            try
            {
                string query = @"SELECT p.*, c.Name as CategoryName 
                                FROM Product p 
                                INNER JOIN ProductCategory c ON p.CategoryID = c.ID 
                                WHERE p.Name LIKE @SearchTerm 
                                OR p.Description LIKE @SearchTerm";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");
                if (connection.State == ConnectionState.Open)
                    connection.Close();
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("\n=== Search Results ===");
                Console.WriteLine("ID\tName\t\t\tCategory\tPrice\tStock");
                Console.WriteLine("==========================================================================");

                bool found = false;
                while (reader.Read())
                {
                    found = true;
                    Console.WriteLine($"{reader["ID"]}\t{reader["Name"]}\t\t{reader["CategoryName"]}\t{reader["Price"]}\t{reader["StockQuantity"]}");
                }
                reader.Close();

                if (!found)
                {
                    Console.WriteLine("No products found matching your search.");
                }
                else if (IsLoggedIn)
                {
                    Console.WriteLine("\nEnter Product ID to add to cart (0 to go back): ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out int productId) && productId > 0)
                    {
                        Console.Write("Enter quantity: ");
                        if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0)
                        {
                            AddToCart(productId, quantity);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public static void SearchByCategory()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("=== Select Category ===");

              
                SqlCommand catCmd = new SqlCommand("SELECT * FROM ProductCategory", connection);
                if (connection.State == ConnectionState.Open)
                    connection.Close();
                connection.Open();
                SqlDataReader catReader = catCmd.ExecuteReader();

                Console.WriteLine("ID\tCategory\tDescription");
                Console.WriteLine("================================================");

                while (catReader.Read())
                {
                    Console.WriteLine($"{catReader["ID"]}\t{catReader["Name"]}\t\t{catReader["Description"]}");
                }
                catReader.Close();

                Console.Write("\nEnter Category ID to search: ");
                if (int.TryParse(Console.ReadLine(), out int categoryId))
                {
                    string query = @"SELECT p.*, c.Name as CategoryName 
                                    FROM Product p 
                                    INNER JOIN ProductCategory c ON p.CategoryID = c.ID 
                                    WHERE p.CategoryID = @CategoryID";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@CategoryID", categoryId);

                    SqlDataReader reader = cmd.ExecuteReader();

                    Console.WriteLine("\n=== Products in Selected Category ===");
                    Console.WriteLine("ID\tName\t\t\tPrice\tStock");
                    Console.WriteLine("==========================================");

                    bool found = false;
                    while (reader.Read())
                    {
                        found = true;
                        Console.WriteLine($"{reader["ID"]}\t{reader["Name"]}\t\t{reader["Price"]}\t{reader["StockQuantity"]}");
                    }
                    reader.Close();

                    if (!found)
                    {
                        Console.WriteLine("No products found in this category.");
                    }
                    else if (IsLoggedIn)
                    {
                        Console.WriteLine("\nEnter Product ID to add to cart (0 to go back): ");
                        string input = Console.ReadLine();

                        if (int.TryParse(input, out int productId) && productId > 0)
                        {
                            Console.Write("Enter quantity: ");
                            if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0)
                            {
                                AddToCart(productId, quantity);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public static void SearchByPriceRange()
        {
            Console.Clear();
            Console.WriteLine("=== Search by Price Range ===");

            Console.Write("Enter minimum price: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal minPrice))
            {
                Console.WriteLine("Invalid minimum price.");
                return;
            }

            Console.Write("Enter maximum price: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal maxPrice))
            {
                Console.WriteLine("Invalid maximum price.");
                return;
            }

            try
            {
                string query = @"SELECT p.*, c.Name as CategoryName 
                                FROM Product p 
                                INNER JOIN ProductCategory c ON p.CategoryID = c.ID 
                                WHERE p.Price BETWEEN @MinPrice AND @MaxPrice 
                                ORDER BY p.Price";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@MinPrice", minPrice);
                cmd.Parameters.AddWithValue("@MaxPrice", maxPrice);
                if (connection.State == ConnectionState.Open)
                    connection.Close();
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("\n=== Products in Price Range ===");
                Console.WriteLine("ID\tName\t\t\tCategory\tPrice\tStock");
                Console.WriteLine("==========================================================================");

                bool found = false;
                while (reader.Read())
                {
                    found = true;
                    Console.WriteLine($"{reader["ID"]}\t{reader["Name"]}\t\t{reader["CategoryName"]}\t{reader["Price"]}\t{reader["StockQuantity"]}");
                }
                reader.Close();

                if (!found)
                {
                    Console.WriteLine($"No products found between ${minPrice} and ${maxPrice}.");
                }
                else if (IsLoggedIn)
                {
                    Console.WriteLine("\nEnter Product ID to add to cart (0 to go back): ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out int productId) && productId > 0)
                    {
                        Console.Write("Enter quantity: ");
                        if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0)
                        {
                            AddToCart(productId, quantity);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public static void AddToCart(int productId, int quantity)
        {
            try
            {
              
                string checkQuery = "SELECT * FROM Product WHERE ID = @ProductID";
                SqlCommand checkCmd = new SqlCommand(checkQuery, connection);
                checkCmd.Parameters.AddWithValue("@ProductID", productId);
                if (connection.State == ConnectionState.Open)
                    connection.Close();
                connection.Open();
                SqlDataReader reader = checkCmd.ExecuteReader();

                if (reader.Read())
                {
                    string productName = reader["Name"].ToString();
                    decimal price = Convert.ToDecimal(reader["Price"]);
                    int stock = Convert.ToInt32(reader["StockQuantity"]);

                    if (stock >= quantity)
                    {
                        reader.Close();

                       
                        string checkOrderQuery = "SELECT ID FROM [Order] WHERE UserID = @UserID AND PaidAt IS NULL";
                        SqlCommand checkOrderCmd = new SqlCommand(checkOrderQuery, connection);
                        checkOrderCmd.Parameters.AddWithValue("@UserID", CurrentUserId);

                        object orderIdObj = checkOrderCmd.ExecuteScalar();
                        int orderId;

                        if (orderIdObj == null)
                        {
                           
                            string createOrderQuery = "INSERT INTO [Order] (UserID, Amount) OUTPUT INSERTED.ID VALUES (@UserID, 0)";
                            SqlCommand createOrderCmd = new SqlCommand(createOrderQuery, connection);
                            createOrderCmd.Parameters.AddWithValue("@UserID", CurrentUserId);
                            orderId = (int)createOrderCmd.ExecuteScalar();
                        }
                        else
                        {
                            orderId = (int)orderIdObj;
                        }

                       
                        string checkItemQuery = "SELECT ID, Quantity FROM OrderItem WHERE OrderID = @OrderID AND ProductID = @ProductID";
                        SqlCommand checkItemCmd = new SqlCommand(checkItemQuery, connection);
                        checkItemCmd.Parameters.AddWithValue("@OrderID", orderId);
                        checkItemCmd.Parameters.AddWithValue("@ProductID", productId);

                        object itemIdObj = checkItemCmd.ExecuteScalar();

                        if (itemIdObj != null)
                        {
                          
                            string updateQuery = "UPDATE OrderItem SET Quantity = Quantity + @Quantity WHERE OrderID = @OrderID AND ProductID = @ProductID";
                            SqlCommand updateCmd = new SqlCommand(updateQuery, connection);
                            updateCmd.Parameters.AddWithValue("@OrderID", orderId);
                            updateCmd.Parameters.AddWithValue("@ProductID", productId);
                            updateCmd.Parameters.AddWithValue("@Quantity", quantity);
                            updateCmd.ExecuteNonQuery();
                        }
                        else
                        {
                        
                            string insertQuery = "INSERT INTO OrderItem (OrderID, ProductID, Quantity, UnitPrice) VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice)";
                            SqlCommand insertCmd = new SqlCommand(insertQuery, connection);
                            insertCmd.Parameters.AddWithValue("@OrderID", orderId);
                            insertCmd.Parameters.AddWithValue("@ProductID", productId);
                            insertCmd.Parameters.AddWithValue("@Quantity", quantity);
                            insertCmd.Parameters.AddWithValue("@UnitPrice", price);
                            insertCmd.ExecuteNonQuery();
                        }

                        
                        UpdateOrderTotal(orderId);

                        Console.WriteLine($"\n  {quantity} x {productName} added to cart!");
                    }
                    else
                    {
                        Console.WriteLine($"\n  Insufficient stock! Only {stock} available.");
                    }
                }
                else
                {
                    Console.WriteLine("\n  Product not found!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding to cart: {ex.Message}");
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public static void UpdateOrderTotal(int orderId)
        {
            try
            {
                string updateQuery = @"UPDATE [Order] 
                                     SET Amount = (SELECT SUM(Quantity * UnitPrice) 
                                                   FROM OrderItem 
                                                   WHERE OrderID = @OrderID)
                                     WHERE ID = @OrderID";

                SqlCommand cmd = new SqlCommand(updateQuery, connection);
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
  
            }
        }

        public static void ShoppingCartScreen()
        {
            Console.Clear();
            Console.WriteLine($"------------------ Shopping Cart ----------------");

            try
            {
               
                string orderQuery = "SELECT ID, Amount FROM [Order] WHERE UserID = @UserID AND PaidAt IS NULL";
                SqlCommand orderCmd = new SqlCommand(orderQuery, connection);
                orderCmd.Parameters.AddWithValue("@UserID", CurrentUserId);
                if (connection.State == ConnectionState.Open)
                    connection.Close();
                connection.Open();
                SqlDataReader orderReader = orderCmd.ExecuteReader();

                if (orderReader.Read())
                {
                    int orderId = (int)orderReader["ID"];
                    decimal totalAmount = Convert.ToDecimal(orderReader["Amount"]);
                    orderReader.Close();

                  
                    string itemsQuery = @"SELECT oi.*, p.Name, p.Description 
                                        FROM OrderItem oi 
                                        INNER JOIN Product p ON oi.ProductID = p.ID 
                                        WHERE oi.OrderID = @OrderID";

                    SqlCommand itemsCmd = new SqlCommand(itemsQuery, connection);
                    itemsCmd.Parameters.AddWithValue("@OrderID", orderId);

                    SqlDataReader itemsReader = itemsCmd.ExecuteReader();

                    Console.WriteLine("Item\t\t\tQuantity\tUnit Price\tTotal");
                    Console.WriteLine("==================================================================");

                    while (itemsReader.Read())
                    {
                        decimal unitPrice = Convert.ToDecimal(itemsReader["UnitPrice"]);
                        int quantity = Convert.ToInt32(itemsReader["Quantity"]);
                        decimal itemTotal = unitPrice * quantity;

                        Console.WriteLine($"{itemsReader["Name"]}\t\t{quantity}\t\t{unitPrice}\t\t{itemTotal}");
                    }
                    itemsReader.Close();

                    Console.WriteLine("==================================================================");
                    Console.WriteLine($"Total Amount: {totalAmount:C}");

                    Console.WriteLine("\nOptions:");
                    Console.WriteLine("1. Checkout");
                    Console.WriteLine("2. Remove Item");
                    Console.WriteLine("3. Update Quantity");
                    Console.WriteLine("4. Continue Shopping");
                    Console.WriteLine("5. Back");
                    Console.Write("\nChoose: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Checkout(orderId, totalAmount);
                            break;
                        case "2":
                            RemoveFromCart(orderId);
                            break;
                        case "3":
                            UpdateCartQuantity(orderId);
                            break;
                        case "4":
                            GetProductCategories();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Your cart is empty!");
                    orderReader.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public static void Checkout(int orderId, decimal totalAmount)
        {
            Console.Clear();
            Console.WriteLine($"------------------ Checkout ----------------");

            if (totalAmount <= 0)
            {
                Console.WriteLine("Your cart is empty!");
                return;
            }

            Console.WriteLine($"Total Amount: {totalAmount:C}");

          
            try
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
                connection.Open();

                string paymentMethodsQuery = "SELECT * FROM PaymentMathod";
                SqlCommand paymentCmd = new SqlCommand(paymentMethodsQuery, connection);
                SqlDataReader paymentReader = paymentCmd.ExecuteReader();

                Console.WriteLine("\nSelect Payment Method:");
                while (paymentReader.Read())
                {
                    Console.WriteLine($"{paymentReader["ID"]}. {paymentReader["MethodName"]}");
                }
                paymentReader.Close();

                Console.Write("\nEnter Payment Method ID: ");
                if (int.TryParse(Console.ReadLine(), out int paymentMethodId))
                {
                  
                    string updateOrderQuery = "UPDATE [Order] SET PaidAt = GETDATE() WHERE ID = @OrderID";
                    SqlCommand updateOrderCmd = new SqlCommand(updateOrderQuery, connection);
                    updateOrderCmd.Parameters.AddWithValue("@OrderID", orderId);
                    updateOrderCmd.ExecuteNonQuery();

                   
                    string paymentTransQuery = "INSERT INTO PaymentTransaction (OrderID, PaymentMathodID) OUTPUT INSERTED.ID VALUES (@OrderID, @PaymentMethodID)";
                    SqlCommand paymentTransCmd = new SqlCommand(paymentTransQuery, connection);
                    paymentTransCmd.Parameters.AddWithValue("@OrderID", orderId);
                    paymentTransCmd.Parameters.AddWithValue("@PaymentMethodID", paymentMethodId);
                    int paymentTransactionId = (int)paymentTransCmd.ExecuteScalar();

                   
                    CreateReceipt(paymentTransactionId, orderId, totalAmount);

                    Console.WriteLine($"\n✅ Order #{orderId} completed successfully!");
                    Console.WriteLine($"Total: {totalAmount:C}");
                    Console.WriteLine($"Paid at: {DateTime.Now}");

                   
                    ViewReceipt(paymentTransactionId);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during checkout: {ex.Message}");
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public static void CreateReceipt(int paymentTransactionId, int orderId, decimal totalAmount)
        {
            try
            {
            
                string receiptPath = $"./Receipts/Receipt_{orderId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

               
                string receiptContent = GenerateReceiptContent(orderId, totalAmount);

                
                string insertReceiptQuery = @"INSERT INTO Receipt (IssuedAt, Notes, ReceiptFilePath, PaymentTransactionID) 
                                             VALUES (GETDATE(), @Notes, @FilePath, @PaymentTransactionID)";

                SqlCommand cmd = new SqlCommand(insertReceiptQuery, connection);
                cmd.Parameters.AddWithValue("@Notes", $"Receipt for Order #{orderId}");
                cmd.Parameters.AddWithValue("@FilePath", receiptPath);
                cmd.Parameters.AddWithValue("@PaymentTransactionID", paymentTransactionId);
                cmd.ExecuteNonQuery();

             
                string directory = Path.GetDirectoryName(receiptPath);
                if (!Directory.Exists(directory) && directory != null)
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(receiptPath, receiptContent);
                Console.WriteLine($"\n Receipt saved as: {receiptPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not create receipt: {ex.Message}");
            }
        }

        public static string GenerateReceiptContent(int orderId, decimal totalAmount)
        {
            string receipt = $"=================================\n";
            receipt += $"          MY MARKET RECEIPT\n";
            receipt += $"=================================\n";
            receipt += $"Order ID: #{orderId}\n";
            receipt += $"Date: {DateTime.Now}\n";
            receipt += $"Customer: {UserName}\n";
            receipt += $"Email: {Email}\n";
            receipt += $"---------------------------------\n";
            receipt += $"Total Amount: ${totalAmount}\n";
            receipt += $"Payment Status: PAID\n";
            receipt += $"=================================\n";
            receipt += $"Thank you for shopping with us!\n";
            receipt += $"=================================\n";

            return receipt;
        }

        public static void ViewReceipt(int paymentTransactionId)
        {
            try
            {
                string query = "SELECT * FROM Receipt WHERE PaymentTransactionID = @PaymentTransactionID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@PaymentTransactionID", paymentTransactionId);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Console.WriteLine("\n=== RECEIPT DETAILS ===");
                    Console.WriteLine($"Receipt ID: {reader["ID"]}");
                    Console.WriteLine($"Issued At: {reader["IssuedAt"]}");
                    Console.WriteLine($"Notes: {reader["Notes"]}");
                    Console.WriteLine($"File Path: {reader["ReceiptFilePath"]}");
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error viewing receipt: {ex.Message}");
            }
        }

        public static void MyOrdersScreen()
        {
            Console.Clear();
            Console.WriteLine($"------------------ My Orders ----------------");

            try
            {
                string query = @"SELECT o.*, pm.MethodName 
                                FROM [Order] o 
                                LEFT JOIN PaymentTransaction pt ON o.ID = pt.OrderID 
                                LEFT JOIN PaymentMathod pm ON pt.PaymentMathodID = pm.ID 
                                WHERE o.UserID = @UserID AND o.PaidAt IS NOT NULL 
                                ORDER BY o.PaidAt DESC";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@UserID", CurrentUserId);
                if (connection.State == ConnectionState.Open)
                    connection.Close();
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("Order ID\tDate\t\t\tTotal\t\tPayment Method");
                Console.WriteLine("====================================================================");

                while (reader.Read())
                {
                    DateTime paidDate = Convert.ToDateTime(reader["PaidAt"]);
                    Console.WriteLine($"{reader["ID"]}\t\t{paidDate:yyyy-MM-dd HH:mm}\t{reader["Amount"]}\t\t{reader["MethodName"]}");
                }
                reader.Close();

                Console.WriteLine("\nEnter Order ID to view details (0 to go back): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int orderId) && orderId > 0)
                {
                    ViewOrderDetails(orderId);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public static void ViewOrderDetails(int orderId)
        {
            Console.Clear();
            Console.WriteLine($"------------------ Order #{orderId} Details ----------------");

            try
            {
                string query = @"SELECT oi.*, p.Name, p.Description 
                                FROM OrderItem oi 
                                INNER JOIN Product p ON oi.ProductID = p.ID 
                                WHERE oi.OrderID = @OrderID";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@OrderID", orderId);

                if (connection.State == ConnectionState.Open)
                    connection.Close();
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("Product\t\t\tQuantity\tUnit Price\tTotal");
                Console.WriteLine("==================================================================");

                while (reader.Read())
                {
                    decimal unitPrice = Convert.ToDecimal(reader["UnitPrice"]);
                    int quantity = Convert.ToInt32(reader["Quantity"]);
                    decimal itemTotal = unitPrice * quantity;

                    Console.WriteLine($"{reader["Name"]}\t\t{quantity}\t\t{unitPrice}\t\t{itemTotal}");
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public static void RemoveFromCart(int orderId)
        {
            Console.Write("Enter Product ID to remove: ");
            if (int.TryParse(Console.ReadLine(), out int productId))
            {
                try
                {
                    string deleteQuery = "DELETE FROM OrderItem WHERE OrderID = @OrderID AND ProductID = @ProductID";
                    SqlCommand cmd = new SqlCommand(deleteQuery, connection);
                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    cmd.Parameters.AddWithValue("@ProductID", productId);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine("✅ Item removed from cart!");
                        UpdateOrderTotal(orderId);
                    }
                    else
                    {
                        Console.WriteLine("❌ Item not found in cart!");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        public static void UpdateCartQuantity(int orderId)
        {
            Console.Write("Enter Product ID: ");
            if (int.TryParse(Console.ReadLine(), out int productId))
            {
                Console.Write("Enter new quantity: ");
                if (int.TryParse(Console.ReadLine(), out int newQuantity) && newQuantity > 0)
                {
                    try
                    {
                  
                        string checkStockQuery = "SELECT StockQuantity FROM Product WHERE ID = @ProductID";
                        SqlCommand checkStockCmd = new SqlCommand(checkStockQuery, connection);
                        checkStockCmd.Parameters.AddWithValue("@ProductID", productId);

                        object stockObj = checkStockCmd.ExecuteScalar();

                        if (stockObj != null)
                        {
                            int stock = (int)stockObj;

                            if (stock >= newQuantity)
                            {
                                string updateQuery = "UPDATE OrderItem SET Quantity = @Quantity WHERE OrderID = @OrderID AND ProductID = @ProductID";
                                SqlCommand updateCmd = new SqlCommand(updateQuery, connection);
                                updateCmd.Parameters.AddWithValue("@Quantity", newQuantity);
                                updateCmd.Parameters.AddWithValue("@OrderID", orderId);
                                updateCmd.Parameters.AddWithValue("@ProductID", productId);

                                int rowsAffected = updateCmd.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    Console.WriteLine("✅ Quantity updated!");
                                    UpdateOrderTotal(orderId);
                                }
                                else
                                {
                                    Console.WriteLine("❌ Item not found in cart!");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"❌ Insufficient stock! Only {stock} available.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
            }
        }

        public static void UserProfileScreen()
        {
            Console.Clear();
            Console.WriteLine($"------------------ User Profile ----------------");
            Console.WriteLine($"Welcome {UserName}!");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"User ID: {CurrentUserId}");

            try
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
                connection.Open();

          
                string statsQuery = @"SELECT 
                                    COUNT(DISTINCT o.ID) as TotalOrders,
                                    SUM(o.Amount) as TotalSpent,
                                    MAX(o.PaidAt) as LastOrderDate
                                    FROM [Order] o 
                                    WHERE o.UserID = @UserID AND o.PaidAt IS NOT NULL";

                SqlCommand statsCmd = new SqlCommand(statsQuery, connection);
                statsCmd.Parameters.AddWithValue("@UserID", CurrentUserId);

                SqlDataReader statsReader = statsCmd.ExecuteReader();

                if (statsReader.Read())
                {
                    int totalOrders = statsReader["TotalOrders"] != DBNull.Value ? Convert.ToInt32(statsReader["TotalOrders"]) : 0;
                    decimal totalSpent = statsReader["TotalSpent"] != DBNull.Value ? Convert.ToDecimal(statsReader["TotalSpent"]) : 0;
                    DateTime? lastOrderDate = statsReader["LastOrderDate"] != DBNull.Value ? Convert.ToDateTime(statsReader["LastOrderDate"]) : (DateTime?)null;

                    Console.WriteLine($"\n=== Your Statistics ===");
                    Console.WriteLine($"Total Orders: {totalOrders}");
                    Console.WriteLine($"Total Spent: ${totalSpent}");
                    Console.WriteLine($"Last Order: {(lastOrderDate.HasValue ? lastOrderDate.Value.ToString("yyyy-MM-dd") : "No orders yet")}");
                }
                statsReader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading statistics: {ex.Message}");
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public static void Logout()
        {
            IsLoggedIn = false;
            CurrentUserId = 0;
            UserName = "";
            Email = "";
            Console.WriteLine("\n✅ Logged out successfully!");
        }
    }
}

