
BankAccount bank = new BankAccount(123456, 1000.00m, "John Doe");

bank.TopUp(500.00m);
bank.Withdraw(200.00m);
decimal balance = bank.PrintStatement();
System.Console.WriteLine($"Account {bank.AccountNumber} ({bank.Owner}) has a balance of {balance:C}.");    
