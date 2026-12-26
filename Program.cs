
 // part1:Factorial
Console.WriteLine("Enter Any Number :");
int number = int.Parse(Console.ReadLine());
long factorial = 1; 
for(int i =1; i<= number; i++)
{
    factorial *= i;
}
Console.WriteLine($"Factorial = {factorial}");


Console.WriteLine("==================================");

// part2 : FizzBuzz Medium

for (int i = 1; i <= 100; i++)
{
    Console.WriteLine($"i={i}");
    if (i % 3 == 0 &&  i% 5 == 0)
    {
        Console.WriteLine("FizzBuzz");
    }
    else if (i % 5 == 0)
    {
        Console.WriteLine("Buzz");
    }
    else if (i%3==0 )
    {
        Console.WriteLine("Fizz");
    }
    Console.WriteLine("-------------");
}