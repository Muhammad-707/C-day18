
public class BankAccount
{
    public int AccountNumber { get; set; }
    public decimal Balance { get; set; }
    public string Owner { get; set; }

    public BankAccount(int accountNumber, decimal balance, string owner)
    {
        AccountNumber = accountNumber;
        Balance = balance;
        Owner = owner;
    }

    public void TopUp(decimal amount)
    {
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
        }
        else
        {
            System.Console.WriteLine("Insufficient funds for this withdrawal.");
        }                                                                                                       
    }

    public decimal PrintStatement()
    {
        return Balance; 
    }
}