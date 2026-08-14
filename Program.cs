class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Please Enter a Number to check the Perfect Number");
        int num = Convert.ToInt32(Console.ReadLine());

        if (num <= 0)
        {
            Console.WriteLine($"{num} is not a perfect number.");
            return;
        }

        int sum = 0;

        // Find all divisors except the number itself and sum them
        for (int i = 1; i < num; i++)
        {
            if (num % i == 0)
            {
                sum += i;
            }
        }

        // Check if sum of divisors equals the number
        if (sum == num)
        {
            Console.WriteLine($"{num} is a perfect number.");
        }
        else
        {
            Console.WriteLine($"{num} is not a perfect number.");
        }
    }
}