//Лабораторная работа
//Делегаты
//Вариант 13
Console.Write("Введите n от 1 до 9: ");
int n = int.Parse(Console.ReadLine()!);
CheckDelegate gragori = Gragori;
GenerateDelegate gen = GenerateNumbers;
Action<int> printNumber = (num) => Console.WriteLine(num);
Console.WriteLine($"{n} - значные числа со строго возрастающими цифрами:");
gen(n, gragori, printNumber);
bool Gragori(int number)
{
    string s = number.ToString();
    {
    for (int i = 0; i < s.Length - 1; i++)
        if (s[i] >= s[i + 1]) return false;
    }
    return true;
}
void GenerateNumbers(int n, CheckDelegate check, Action<int> put)
{
    int start = (int)Math.Pow(10, n - 1);
    int end = (int)Math.Pow(10, n) - 1;
    for (int i = start; i <= end; i++)
    {
        if (check(i)) put(i);
    }
}
delegate bool CheckDelegate(int number);
delegate void GenerateDelegate(int n, CheckDelegate check, Action<int> output);