Console.WriteLine("Balance = 500");
Console.WriteLine($"The amount to be withdrawn");
double withdrawa = double.Parse(Console.ReadLine());
Console.WriteLine($"Withdrawn =  {withdrawa}");
  int balance = 500;
if(withdrawa>0 && withdrawa%5==0 && withdrawa<= balance)
{
    balance -= (int)withdrawa;
    Console.WriteLine($"Remaining Balance : {balance}");
    Console.WriteLine("Valid Withdrawal ");
}
else
    Console.WriteLine("Invalid Withdrawal ");

