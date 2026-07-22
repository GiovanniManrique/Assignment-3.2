
int[] numbers1 = { 1, 5, 3 };
int[] numbers2 = { 9, 8, 3 };
int[] numbers3 = { 1, 2, 3 };

Console.WriteLine(Search(numbers1, 5)); // 1
Console.WriteLine(Search(numbers2, 3)); // 2
Console.WriteLine(Search(numbers3, 4)); // -1

static int Search(int[] numbers, int item)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] == item)
        {
            return i;
        }
    }

    return -1;
} 
