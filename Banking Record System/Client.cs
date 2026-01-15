namespace Banking_Record_System;

internal class Client
{
    internal string Name { get; }
    internal string Username { get; }
    internal string NationalId { get; }
    internal string Password { get; set; }
    internal decimal Balance { get; set; }

    internal Client(string name, string username, string nationalId, string password, decimal balance = 0)
    {
        this.Name = name;
        this.Username = username;
        this.NationalId = nationalId;
        this.Password = password;
        this.Balance = balance;
    }

    internal void WithdrawAmount(decimal amount)
    {
        this.Balance -= amount;
    }
    internal void DepositAmount(decimal amount)
    {
        this.Balance += amount;
    }
    internal bool IsWithdrawValid(decimal amount)
    {
        return amount > 0 && amount <= this.Balance;
    }
    internal bool IsDepositValid(decimal amount)
    {
        return amount > 0;
    }
    internal void TransferMoney(Client recipient, decimal amount)
    {
        this.WithdrawAmount(amount);
        recipient.DepositAmount(amount);
    }
    internal bool ValidatePassword(string oldPassword)
    {
        return this.Password == oldPassword;
    }
    internal void DisplayInformation()
    {
        Console.WriteLine($"Name: {this.Name}\nUsername: {this.Username}\nNational ID: {this.NationalId}\nBalance: {this.Balance:C2}\nPassword: {this.Password}");
    }
}