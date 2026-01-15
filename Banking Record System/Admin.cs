internal class Admin
{
    internal string Name { get; }
    internal string Username { get; }
    internal string NationalId { get; }
    internal string Password { get; set; }
    internal Admin(string name, string username, string nationalId, string password)
    {
        this.Name = name;
        this.Username = username;
        this.NationalId = nationalId;
        this.Password = password;
    }
    internal bool ValidatePassword(string oldPassword)
    {
        return this.Password == oldPassword;
    }
    internal void DisplayInformation()
    {
        Console.WriteLine($"Name: {this.Name}\nUsername: {this.Username}\nNational ID: {this.NationalId}\nPassword: {this.Password}");
    }

}
