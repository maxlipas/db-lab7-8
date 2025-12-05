//Работа с датой и временем. 11вариант Высокий уровень

using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
try
{
    Console.WriteLine($"Введите название кинотеатра:");
    string teat = Console.ReadLine();
    int num = 1;
    Console.Write("Введите количество фильмов:");
    int n = int.Parse(Console.ReadLine());
    kino[] people = new kino[n];
    for (int i = 0; i < people.Length; i++)
    {
        Console.WriteLine($"Введите данные об {i + 1} фильме:");
        Console.Write("Введите дату сеанса:");
        people[i].date = DateTime.Parse(Console.ReadLine());
        Console.Write("Введите название фильма:");
        people[i].name = Console.ReadLine();
        Console.Write("Введите жанр:");
        people[i].janr = Console.ReadLine();
        Console.Write("Введите время начала:");
        people[i].nachalo = TimeSpan.Parse(Console.ReadLine());
        Console.Write("Введите длительност(в минутах):");
        people[i].time = int.Parse(Console.ReadLine());
    }

    Console.WriteLine($"фильмы в кинотеатре {teat}: ");
    foreach (kino emp in people)
    {

        if (emp.date.DayOfWeek == DayOfWeek.Saturday || emp.date.DayOfWeek == DayOfWeek.Sunday)
        {
            emp.Print2(num);
        }

        else
        {
            emp.Print2(num);
        }
        num++;
    }


}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
struct kino
{
    public DateTime date;
    public string name;
    public string janr;
    public TimeSpan nachalo;
    public int time;

    public void Print1(int num)
    {
        TimeSpan konec = nachalo.Add(TimeSpan.FromMinutes(time));
        Console.WriteLine($"фильм №{num} {name} {konec}");
    }
    public void Print2(int num)
    {
        TimeSpan konec = nachalo.Add(TimeSpan.FromMinutes(time));
        Console.WriteLine($"фильм №{num} {name} начинается в: {nachalo} длится: {time} заканчивается в: {konec} жанр: {janr}");
    }

    
}
