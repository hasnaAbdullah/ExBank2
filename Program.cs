namespace ExBank2
{
    internal class Program
    {
       
        static void Main(string[] args)
        {
            string[] owners = new string[100]; //account owners
            string[] accounts = new string[100]; //100 accounts
            double[] balances = new double[100];   //balances for each account
           double[] deposits = new double[100];   //deposits for each account                                     
            int LastAccountIndex = -1;

            while (true)
            {
                Console.WriteLine("Welcome to the Bank System");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Deposit Money");
                Console.WriteLine("3. Withdraw Money");
                Console.WriteLine("4. Check Balance");
                Console.WriteLine("5. Transfer Money");
                Console.WriteLine("6. Exit");
                Console.Write("Please select an option: ");
                int option = int.Parse(Console.ReadLine());

                switch (option)
                {
                    case 1:
                        //Phase2: input &  //Phase3: processing
                        Console.Write("Enter your name: ");
                        owners[LastAccountIndex + 1] = Console.ReadLine();
                        Console.Write("Enter initial deposit amount: ");
                        balances[LastAccountIndex + 1] = double.Parse(Console.ReadLine());
                        accounts[LastAccountIndex + 1] = "ACC" + (LastAccountIndex + 1); //processing order

                        //Phase4: output
                        Console.WriteLine("Account created successfully!");
                        Console.WriteLine("Account Number: " + accounts[LastAccountIndex + 1]);

                        LastAccountIndex++;
                        break;




                    case 2:
                        Console.Write("Enter account number: ");
                        string depAcc = Console.ReadLine();

                        Console.Write("Enter deposit amount: ");
                        double depAmount = double.Parse(Console.ReadLine());

                        bool depFound = false;

                        for (int h = 0; h <= LastAccountIndex; h++)
                        {
                            if (accounts[h].ToUpper() == depAcc.ToUpper()) ;
                            balances[h] += depAmount;
                            Console.WriteLine("Deposit successful");
                            Console.WriteLine("New balance: " + balances[h]);
                            depFound = true;

                            break;
                        }
                
                if (depFound)
                {
                    Console.WriteLine("Account not found");
                }
            
                        break;
                    case 3:
                    Console.Write("Enter account number: ");
                    string WithdrawACC= Console.ReadLine();

                    Console.Write("Enter withdraw amount: ");
                    double withAmount = double.Parse(Console.ReadLine());

                    bool withFound = false;

                    for (int i = 0; i <= LastAccountIndex; i++)
                    {
                        if (accounts[i] == WithdrawACC)
                        {
                            if (balances[i] >= withAmount)
                            {
                                balances[i] -= withAmount;
                                Console.WriteLine("Withdrawal successful");
                                Console.WriteLine("Remaining balance: " + balances[i]);
                            }
                            else
                            {
                                Console.WriteLine("Insufficient balance");
                            }

                            withFound = true;
                            break;
                        }
                    }

                    if (withFound)
                    {
                        Console.WriteLine("Account not found");
                    }
                    break;

                case 4:
                    Console.Write("Enter account number: ");
                    string chkAcc = Console.ReadLine();

                    bool chkFound = false;

                    for (int i = 0; i <= LastAccountIndex; i++)
                    {
                        if (accounts[i] == chkAcc)
                        {
                            Console.WriteLine("Your balance is: " + balances[i]);
                            chkFound = true;
                            break;
                        }
                    }

                    if (chkFound)
                    {
                        Console.WriteLine("Account not found");
                    }
                    break;
                case 5:
                    Console.Write("Enter sender account number: ");
                    string senderAcc = Console.ReadLine();

                    Console.Write("Enter receiver account number: ");
                    string receiverAcc = Console.ReadLine();

                    Console.Write("Enter transfer amount: ");
                    double amount = double.Parse(Console.ReadLine());

                    int senderIndex = -1;
                    int receiverIndex = -1;

                    for (int i = 0; i <= LastAccountIndex; i++)
                    {
                        if (accounts[i] == senderAcc)
                            senderIndex = i;

                        if (accounts[i] == receiverAcc)
                            receiverIndex = i;
                    }

                    if (senderIndex == -1 || receiverIndex == -1)
                    {
                        Console.WriteLine("One or both accounts not found");
                    }
                    else if (balances[senderIndex] < amount)
                    {
                        Console.WriteLine("Insufficient balance");
                    }
                    else
                    {
                        balances[senderIndex] -= amount;
                        balances[receiverIndex] += amount;

                        Console.WriteLine("Transfer successful");
                        Console.WriteLine("Sender new balance: " + balances[senderIndex]);
                        Console.WriteLine("Receiver new balance: " + balances[receiverIndex]);
                    }
                    break;
         
                    
                }

                Console.WriteLine("Thank you for using the Bank System, press any key");
                Console.ReadLine();
                Console.Clear();

            }


        }
    }


}
// End of File



