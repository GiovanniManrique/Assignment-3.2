Console.Write("Enter the number of rows: ");
int rows = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter the number of columns: ");
int columns = Convert.ToInt32(Console.ReadLine());

int[,] matrix = new int[rows, columns];

for (int row = 0; row < rows; row++)
{
    for (int column = 0; column < columns; column++)
    {
        Console.Write($"Enter value for row {row + 1}, column {column + 1}: ");
        matrix[row, column] = Convert.ToInt32(Console.ReadLine());
    }
}

Console.WriteLine("\nMatrix:");

for (int row = 0; row < rows; row++)
{
    Console.Write("| ");

    for (int column = 0; column < columns; column++)
    {
        Console.Write($"{matrix[row, column],3} | ");
    }

    Console.WriteLine();
} 
