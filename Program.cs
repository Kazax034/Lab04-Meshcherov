
Console.Write("Введите свой возраст: ");
int age = Convert.ToInt32(Console.ReadLine());

if (age >= 18)
{
    Console.WriteLine("Доступ разрешён");
}
else
{
    Console.WriteLine("Доступ запрещён");
}


Console.Write("Введите номер месяца (1-12): ");
int month = Convert.ToInt32(Console.ReadLine());

if (month == 12 || month == 1 || month == 2)
{
    Console.WriteLine("Зима");
}
else if (month >= 3 && month <= 5)
{
    Console.WriteLine("Весна");
}
else if (month >= 6 && month <= 8)
{
    Console.WriteLine("Лето");
}
else if (month >= 9 && month <= 11)
{
    Console.WriteLine("Осень");
}
else
{
    Console.WriteLine("Неверный месяц");
}


