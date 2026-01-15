namespace Banking_Record_System;

internal class App
{
    internal static Client LoginClient(Client[] users)
    {
        while (true)
        {
            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                Console.WriteLine("Please Enter Valid Data.");
                continue;
            }
            Client found = null;
            foreach (var user in users)
            {
                if (user == null)
                    continue;
                if (user.Username == username)
                {
                    found = user;
                    break;
                }
            }
            if (found != null && password == found.Password)
            {
                Console.WriteLine($"Welcome, {found.Name}");
                return found;
            }
            else if (found != null)
            {
                Console.WriteLine($"Invalid Password");
                return null;
            }
            else
            {
                Console.WriteLine($"{username} is Not Registered on the System");
                return null;
            }
        }
    }
    internal static Admin LoginAdmin(Admin[] users)
    {
        while (true)
        {
            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                Console.WriteLine("Please Enter Valid Data.");
                continue;
            }
            Admin found = null;
            foreach (var user in users)
            {
                if (user == null)
                    continue;
                if (user.Username == username)
                {
                    found = user;
                    break;
                }
            }
            if (found != null && password == found.Password)
            {
                Console.WriteLine($"Welcome, {found.Name}");
                return found;
            }
            else if (found != null)
            {
                Console.WriteLine($"Invalid Password");
                return null;
            }
            else
            {
                Console.WriteLine($"{username} is Not Registered on the System");
                return null;
            }
        }
    }
    internal static void RegisterAdmin(Admin[] users)
    {
        Console.Write("Name: ");
        string name = Console.ReadLine();
        Console.Write("Username: ");
        string username = Console.ReadLine();
        Console.Write("National ID: ");
        string nationalId = Console.ReadLine();
        Console.Write("Password: ");
        string password = Console.ReadLine();
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(nationalId) || string.IsNullOrEmpty(password))
        {
            Console.WriteLine("Null Data Not Allowed.");
            return;
        }
        if (SearchAdmin(username, nationalId, users))
        {
            Console.WriteLine("Admin is Already Registered.");
            return;
        }
        for (int i = 0; i < users.Length; i++)
        {
            if (users[i] is null)
            {
                users[i] = new Admin(name, username, nationalId, password);
                Console.WriteLine("Registertion Done");
                return;
            }
        }
    }
    internal static void RegisterClient(Client[] users)
    {
        Console.Write("Name: ");
        string name = Console.ReadLine();
        Console.Write("Username: ");
        string username = Console.ReadLine();
        Console.Write("National ID: ");
        string nationalId = Console.ReadLine();
        Console.Write("Password: ");
        string password = Console.ReadLine();
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(nationalId) || string.IsNullOrEmpty(password))
        {
            Console.WriteLine("Null Data Not Allowed.");
            return;
        }
        if (SearchClient(username, nationalId, users))
        {
            Console.WriteLine("Admin is Already Registered.");
            return;
        }
        for (int i = 0; i < users.Length; i++)
        {
            if (users[i] is null)
            {
                users[i] = new Client(name, username, nationalId, password);
                Console.WriteLine("Registertion Done");
                return;
            }
        }
    }
    internal static void AdminProcess(Admin admin, Admin[] admins, Client[] clients)
    {
        bool isLoggedIn = true;
        bool isFound = false;
        while (isLoggedIn)
        {
            Console.WriteLine("##################################################");
            Console.WriteLine("1. List All Clients.");
            Console.WriteLine("2. Add a New Client Account.");
            Console.WriteLine("3. Modify An Client Account.");
            Console.WriteLine("4. Close An Client Account.");
            Console.WriteLine("5. Add a New Admin Account.");
            Console.WriteLine("6. List All Admins.");
            Console.WriteLine("7. Display Information.");
            Console.WriteLine("8. Reset Password.");
            Console.WriteLine("9. Logout.");
            string choice = Console.ReadLine();
            if (choice != null)
            {
                switch (choice)
                {
                    case "1":
                        // List All Clients
                        foreach (var user in clients)
                        {
                            if (user == null)
                                continue;
                            user.DisplayInformation();
                            Console.WriteLine();
                        }
                        break;
                    case "2":
                        // Add a New Client Account
                        RegisterClient(clients);
                        break;
                    case "3":
                        // Modify An Client Account
                        isFound = false;
                        Console.Write("Username: ");
                        string client_Username = Console.ReadLine();
                        if (string.IsNullOrEmpty(client_Username))
                        {
                            Console.WriteLine("Invalid Username.");
                            continue;
                        }
                        int index = -1;
                        for (int i = 0; i < clients.Length; i++)
                        {
                            if (clients[i] != null && clients[i].Username == client_Username)
                            {
                                index = i;
                                isFound = true;
                                break;
                            }
                        }
                        if (!isFound)
                        {
                            Console.WriteLine("Client Account Not Found.");
                            break;
                        }
                        Console.Write("Enter New Password: ");
                        string clientPassword = Console.ReadLine();

                        if (string.IsNullOrEmpty(clientPassword))
                        {
                            Console.WriteLine("Invalid Password.");
                            break;
                        }
                        clients[index].Password = clientPassword;
                        Console.WriteLine("Password Modified Successfully.");
                        break;
                    case "4":
                        // Close An Client Account
                        isFound = false;
                        Console.Write("Username: ");
                        string username = Console.ReadLine();
                        if (string.IsNullOrEmpty(username))
                        {
                            Console.WriteLine("Invalid Username.");
                            continue;
                        }
                        for (int i = 0; i < clients.Length; i++)
                        {
                            if (clients[i] != null && clients[i].Username == username)
                            {
                                isFound = true;
                                clients[i] = null;
                                Console.WriteLine("Client Account Closed Successfully.");
                                break;
                            }
                        }
                        if (!isFound)
                        {
                            Console.WriteLine("Client Account Not Found.");
                        }
                        break;
                    case "5":
                        // Add a New Admin Account
                        RegisterAdmin(admins);
                        break;
                    case "6":
                        // List All Admins
                        foreach (var user in admins)
                        {
                            if (user == null)
                                continue;
                            user.DisplayInformation();
                            Console.WriteLine();
                        }
                        break;
                    case "7":
                        // Display Information
                        admin.DisplayInformation();
                        break;
                    case "8":
                        // Reset Password
                        Console.Write("Enter Your Old Password: ");
                        string oldPassword = Console.ReadLine();
                        if (string.IsNullOrEmpty(oldPassword) || !admin.ValidatePassword(oldPassword))
                        {
                            Console.WriteLine("Invalid Old Password.");
                            continue;
                        }
                        Console.Write("Enter Your New Password: ");
                        string newPassword = Console.ReadLine();
                        if (string.IsNullOrEmpty(newPassword))
                        {
                            Console.WriteLine("Invalid Password.");
                            continue;
                        }
                        admin.Password = newPassword;
                        Console.WriteLine("Password Reset Done Successfully.");
                        break;
                    case "9":
                        // Logout
                        Console.WriteLine("GoodBye");
                        isLoggedIn = false;
                        break;
                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
            }
        }
    }
    internal static void ClientProcess(Client client, Client[] users)
    {
        bool isLoggedIn = true;
        while (isLoggedIn)
        {
            Console.WriteLine("##################################################");
            Console.WriteLine("1. Balance Enquiry.");
            Console.WriteLine("2. Withdraw Amount.");
            Console.WriteLine("3. Deposit Amount.");
            Console.WriteLine("4. Transfer Money.");
            Console.WriteLine("5. Display Information.");
            Console.WriteLine("6. Reset Password.");
            Console.WriteLine("7. Logout.");
            string choice = Console.ReadLine();
            if (choice != null)
            {
                string amount;
                decimal withdrawAmount, depositAmount, transferAmount;
                switch (choice)
                {
                    case "1":
                        // Balance Enquiry
                        Console.WriteLine($"Your Balance is: {client.Balance:C2}");
                        break;
                    case "2":
                        // Withdraw Amount
                        Console.Write("Enter The Amount: ");
                        amount = Console.ReadLine();
                        if (amount == null)
                        {
                            Console.WriteLine("Invalid Amount.");
                            continue;
                        }
                        withdrawAmount = Convert.ToDecimal(amount);
                        if (!client.IsWithdrawValid(withdrawAmount))
                        {
                            Console.WriteLine("Amount Must Be Greater Than 0 and Less than Or Equal Your Balance");
                            continue;
                        }
                        client.WithdrawAmount(withdrawAmount);
                        Console.WriteLine($"Your New Balance is: {client.Balance:C2}");
                        Console.WriteLine("Withdraw Done Successfully.");
                        break;
                    case "3":
                        // Deposit Amount
                        Console.Write("Enter The Amount: ");
                        amount = Console.ReadLine();
                        if (amount == null)
                        {
                            Console.WriteLine("Invalid Amount.");
                            continue;
                        }
                        depositAmount = Convert.ToDecimal(amount);
                        if (!client.IsDepositValid(depositAmount))
                        {
                            Console.WriteLine("Amount Must Be Greater Than 0");
                            continue;
                        }
                        client.DepositAmount(depositAmount);
                        Console.WriteLine($"Your New Balance is: {client.Balance:C2}");
                        Console.WriteLine("Deposit Done Successfully.");
                        break;
                    case "4":
                        // Transfer Money
                        Console.Write("Enter The Amount: ");
                        amount = Console.ReadLine();
                        if (amount == null)
                        {
                            Console.WriteLine("Invalid Amount.");
                            continue;
                        }
                        transferAmount = Convert.ToDecimal(amount);
                        if (!client.IsWithdrawValid(transferAmount))
                        {
                            Console.WriteLine("Amount Must Be Greater Than 0 and Less than Or Equal Your Balance");
                            continue;
                        }
                        Console.Write("Enter The Recipient Username: ");
                        string recipientUsername = Console.ReadLine();
                        if (recipientUsername == null)
                        {
                            Console.WriteLine("Invalid Username.");
                            continue;
                        }
                        bool found = false;
                        foreach (var user in users)
                        {
                            if (user != null && user.Username == recipientUsername)
                            {
                                found = true;
                                client.TransferMoney(user, transferAmount);
                                Console.WriteLine($"You Transfered {transferAmount:C2} to {user.Name} Account.");
                                Console.WriteLine($"Your New Balance is: {client.Balance:C2}");
                                Console.WriteLine("Transfer Done Successfully.");
                                break;
                            }
                        }
                        if (!found)
                        {
                            Console.WriteLine($"{recipientUsername} didn't Registered on The System");
                        }
                        break;
                    case "5":
                        // Display Information
                        client.DisplayInformation();
                        break;
                    case "6":
                        // Reset Password
                        Console.Write("Enter Your Old Password: ");
                        string oldPassword = Console.ReadLine();
                        if (oldPassword == null || !client.ValidatePassword(oldPassword))
                        {
                            Console.WriteLine("Invalid Old Password.");
                            continue;
                        }
                        Console.Write("Enter Your New Password: ");
                        string newPassword = Console.ReadLine();
                        if (newPassword == null)
                        {
                            Console.WriteLine("Invalid Password.");
                            continue;
                        }
                        client.Password = newPassword;
                        Console.WriteLine("Password Reset Done Successfully.");
                        break;
                    case "7":
                        // Logout
                        Console.WriteLine("GoodBye");
                        isLoggedIn = false;
                        break;
                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
            }
        }
    }
    internal static bool SearchAdmin(string Username, string nationalId, Admin[] users)
    {
        foreach (var user in users)
        {
            if (user is not null)
            {
                if (user.Username == Username && user.NationalId == nationalId)
                    return true;
            }
        }
        return false;
    }
    internal static bool SearchClient(string Username, string nationalId, Client[] users)
    {
        foreach (var user in users)
        {
            if (user is not null)
            {
                if (user.Username == Username && user.NationalId == nationalId)
                    return true;
            }
        }
        return false;
    }
}
