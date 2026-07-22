Console.Write("Enter the first number: ");
int firstNumber = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter the second number: ");
int secondNumber = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter the third number: ");
int thirdNumber = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter the fourth number: ");
int fourthNumber = Convert.ToInt32(Console.ReadLine());

CalculateTotalAndAverage(
    out int total,
    out double average,
    firstNumber,
    secondNumber,
    thirdNumber,
    fourthNumber
);

Console.WriteLine($"\nTotal: {total}");
Console.WriteLine($"Average: {average:F2}");

static void CalculateTotalAndAverage(
    out int total,
    out double average,
    params int[] numbers)
{
    total = 0;

    foreach (int number in numbers)
    {
        total += number;
    }

    average = (double)total / numbers.Length;
} 