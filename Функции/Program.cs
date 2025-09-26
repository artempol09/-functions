using System;
using System.Linq;

Console.WriteLine("7.4 Максимум трех выражений");
int a1 = 1, b1 = 2;
int result1 = (int)MaxOfThreeExpressions(a1, b1);
Console.WriteLine($"При a={a1}, b={b1}: максимум = {result1:F4}");

Console.WriteLine("7.9 Подсчет повторений числа в массиве");
int[] numbers = { 1, 2, 3, 4, 2, 5, 2, 6, 7, 8 };
int n = 2;
int count = CountOccurrences(numbers, n);
Console.WriteLine($"Число {n} встречается {count} раз(а) в массиве: [{string.Join(", ", numbers)}]");

Console.WriteLine("7.10 Подсчет символов в строке");
string text = "Всем привет, как дела?";
char symbol = 'е';
int charCount = CountCharOccurrences(text, symbol);
Console.WriteLine($"Символ '{symbol}' встречается {charCount} раз(а) в строке: \"{text}\"");

Console.WriteLine("7.11 Максимальный элемент и количество максимумов");
int[] numbers2 = { 1, 5, 3, 5, 2, 5, 4 };
int maxCount = CountMaxElements(numbers2);
Console.WriteLine($"В массиве [{string.Join(", ", numbers2)}] максимальный элемент встречается {maxCount} раз(а)");

Console.WriteLine("7.16 Замена диагональных элементов матрицы на нули");
int[,] matrix = {
            {1, 2, 3},
            {4, 5, 6},
            {7, 8, 9}
        };
Console.WriteLine("Исходная матрица:");
PrintMatrix(matrix);
ReplaceDiagonalWithZeros(matrix);
Console.WriteLine("После замены диагонали:");
PrintMatrix(matrix);

Console.WriteLine("7.17 Замена отрицательных элементов на единицы");
int[,] matrix2 = {
            {1, -2, 3},
            {-4, 5, -6},
            {7, -8, 9}
        };
Console.WriteLine("Исходная матрица:");
PrintMatrix(matrix2);
ReplaceNegativesWithOnes(matrix2);
Console.WriteLine("После замены отрицательных:");
PrintMatrix(matrix2);

Console.WriteLine("7.18 Сумма минимальных элементов по строкам");
int[,] matrix3 = {
            {3, 1, 4},
            {2, 5, 1},
            {4, 3, 2}
        };
Console.WriteLine("Матрица:");
PrintMatrix(matrix3);
int result = SumOfRowMinimums(matrix3);
Console.WriteLine($"Сумма минимальных элементов по строкам: {result}");

Console.WriteLine("7.21 Реверс строки");
string original = "Hello World!";
string reversed = ReverseString(original);
Console.WriteLine($"Оригинал: {original}");
Console.WriteLine($"Реверс: {reversed}");

Console.WriteLine("7.22 Добавление символов в начало строки");
string str = "Test";
string modified = AddSymbolsToBeginning(str);
Console.WriteLine($"Исходная: {str}");
Console.WriteLine($"Модифицированная: {modified}");
Console.WriteLine("7.23 Строка из повторяющихся символов");
char ch = '*';
int k = 5;
string repeated = CreateRepeatedString(ch, k);
Console.WriteLine($"Символ '{ch}' повторенный {k} раз: {repeated}");

Console.WriteLine("7.24 Сумма первых n элементов массива");
int[] array3 = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
int n2 = 4;
int sumFirstN = SumFirstNElements(array3, n2);
Console.WriteLine($"Сумма первых {n2} элементов массива [{string.Join(", ", array3)}]: {sumFirstN}");

double MaxOfThreeExpressions(double a, double b)
{
    double x = Math.Cos(a + b) * 2;
    double y = Math.Sin(a + b);
    double z = Math.Pow(a, b);

    return Math.Max(Math.Max(x, y), z);
}

int CountOccurrences(int[] array, int number)
{
    int count = 0;
    foreach (int element in array)
    {
        if (element == number)
            count++;
    }
    return count;
}

int CountCharOccurrences(string text, char symbol)
{
    int count = 0;
    foreach (char c in text)
    {
        if (c == symbol)
            count++;
    }
    return count;
}

int CountMaxElements(int[] array)
{
    if (array.Length == 0) return 0;

    int max = array[0];
    int count = 1;

    for (int i = 1; i < array.Length; i++)
    {
        if (array[i] > max)
        {
            max = array[i];
            count = 1;
        }
        else if (array[i] == max)
        {
            count++;
        }
    }
    return count;
}

void ReplaceDiagonalWithZeros(int[,] matrix)
{
    int size = Math.Min(matrix.GetLength(0), matrix.GetLength(1));
    for (int i = 0; i < size; i++)
    {
        matrix[i, i] = 0;
    }
}

void ReplaceNegativesWithOnes(int[,] matrix)
{
    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            if (matrix[i, j] < 0)
                matrix[i, j] = 1;
        }
    }
}

int SumOfRowMinimums(int[,] matrix)
{
    int sum = 0;
    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        int min = matrix[i, 0];
        for (int j = 1; j < matrix.GetLength(1); j++)
        {
            if (matrix[i, j] < min)
                min = matrix[i, j];
        }
        sum += min;
    }
    return sum;
}

string ReverseString(string input)
{
    char[] charArray = input.ToCharArray();
    Array.Reverse(charArray);
    return new string(charArray);
}

string AddSymbolsToBeginning(string input)
{
    return "++++" + "-----" + input;
}

string CreateRepeatedString(char symbol, int count)
{
    return new string(symbol, count);
}

int SumFirstNElements(int[] array, int n)
{
    int sum = 0;
    int elementsToSum = Math.Min(n, array.Length);

    for (int i = 0; i < elementsToSum; i++)
    {
        sum += array[i];
    }
    return sum;
}

void PrintMatrix(int[,] matrix)
{
    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            Console.Write(matrix[i, j] + "\t");
        }
        Console.WriteLine();
    }
}
