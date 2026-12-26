//Console.WriteLine("Balance = 500");
//Console.WriteLine($"The amount to be withdrawn");
//double withdrawa = double.Parse(Console.ReadLine());
//Console.WriteLine($"Withdrawn =  {withdrawa}");
//int balance = 500;
//if (withdrawa > 0 && withdrawa % 5 == 0 && withdrawa <= balance)
//{
//    balance -= (int)withdrawa;
//    Console.WriteLine($"Remaining Balance : {balance}");
//    Console.WriteLine("Valid Withdrawal ");
//}
//else
//    Console.WriteLine("Invalid Withdrawal ");


Console.WriteLine("Enter your Yearly income :");
double yearlyIncome = double.Parse(Console.ReadLine());
Console.WriteLine($"Yearly income :{yearlyIncome}");
double tax = 0;
if (yearlyIncome <= 5000)
{
    Console.WriteLine($"The tax on the first 5,000=0%");
}
else if (yearlyIncome >= 5000 && yearlyIncome <= 10000)
{
     tax = (yearlyIncome-5000) *0.05;
    Console.WriteLine($"The tax on the Yearly income bteween 5000 and 10000 = 5% : {tax}");

}
else if (yearlyIncome >= 10000 && yearlyIncome <= 20000)
{
   tax = (yearlyIncome-10000) * 0.10 + 5000 * 0.05;
    Console.WriteLine($"The tax on the Yearly income between 10000 and 20000 = 10% : {tax}");

}
else 
{
    tax = (yearlyIncome-20000) *0.20 + 10000 * 0.10 + 5000 * 0.05;
    Console.WriteLine($"The tax on the Yearly income > 20000 = 20% : {tax}");

}






