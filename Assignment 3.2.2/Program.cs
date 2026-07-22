Console.WriteLine("Input the size of the square matrix: ");

int size = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Input elements in the first matrix: ");

int[,] firstMatrix = new int[size, size];

int[,] secondMatrix = new int[size, size];


for (int i = 0; i < size; i++)
{

    for (int j = 0; j < size; j++)
    {
        Console.Write($"Element [{i}],[{j}] : ");

        firstMatrix[i, j] = Convert.ToInt32(Console.ReadLine());


    }
}



Console.WriteLine("Input elements in the second matrix: ");

for (int i = 0; i < size; i++)
{

    for (int j = 0; j < size; j++)
    {

        Console.Write($"Element [{i}],[{j}] : ");

        secondMatrix[i, j] = Convert.ToInt32(Console.ReadLine());


    }
}


int[,] resultMatrix = new int[size, size];

for (int i = 0; i < size; i++)
{

    for (int j = 0; j < size; j++)
    {
      

        resultMatrix[i, j] = firstMatrix[i, j] + secondMatrix[i, j];

    }
}


Console.WriteLine("The First matrix is:");

for (int i = 0; i < size; i++)
{

    for (int j = 0; j < size; j++) 
    { 

        Console.Write($"{firstMatrix[i, j]} ");

    }

    Console.WriteLine();
}

Console.WriteLine("The second matrix is:");

for (int i = 0; i < size; i++)
{

    for (int j = 0; j < size; j++)
    {


        Console.Write($"{secondMatrix[i, j]} ");

    }
    Console.WriteLine();
}

Console.WriteLine("The result matrix is:");

for (int i = 0; i < size; i++)
{

    for (int j = 0; j < size; j++)
    {


        Console.Write($"{resultMatrix[i, j]} ");

    }
    Console.WriteLine();
}

