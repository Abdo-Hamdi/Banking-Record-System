namespace Banking_Record_System;

internal class Program
{
    static void Main(string[] args)
    {
        Admin[] admins = new Admin[10];
        Client[] clients = new Client[10];
        while (true)
        {
            Console.WriteLine("###############################################################");
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
            string registerOrLogin = Console.ReadLine();
            switch (registerOrLogin)
            {
                case "1":
                    Console.WriteLine("###############################################################");
                    Console.WriteLine("1. Main Menu");
                    Console.WriteLine("2. Register as Admin");
                    Console.WriteLine("3. Register as Client");
                    string adminOrClient = Console.ReadLine();
                    switch (adminOrClient)
                    {
                        case "1":
                            continue;
                        case "2":
                            App.RegisterAdmin(admins);
                            break;
                        case "3":
                            App.RegisterClient(clients);
                            break;
                        default:
                            Console.WriteLine("Invaild Choice");
                            break;
                    }
                    break;
                case "2":
                    Console.WriteLine("###############################################################");
                    Console.WriteLine("1. Main Menu");
                    Console.WriteLine("2. Login as Admin");
                    Console.WriteLine("3. Login as Client");
                    adminOrClient = Console.ReadLine();
                    switch (adminOrClient)
                    {
                        case "1":
                            continue;
                        case "2":
                            Admin admin = App.LoginAdmin(admins);
                            if (admin != null)
                            {
                                App.AdminProcess(admin, admins, clients);
                            }
                            break;
                        case "3":
                            Client client = App.LoginClient(clients);
                            if (client != null)
                            {
                                App.ClientProcess(client, clients);
                            }
                            break;
                        default:
                            Console.WriteLine("Invaild Choice");
                            break;
                    }
                    break;
                case "3":
                    Console.WriteLine("GoodBye");
                    return;
                default:
                    Console.WriteLine("Invaild Choice");
                    continue;
            }
        }
    }
}
