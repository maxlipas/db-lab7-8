//Структуры Средний уровень 21вариант
try
{
    DateTime now = DateTime.Now;
    int num = 1;
    Console.Write("Введите количество сотрудников:");
    int n = int.Parse(Console.ReadLine());
    Employee[] people = new Employee[n];
    for (int i = 0; i < people.Length; i++)
    {
        Console.WriteLine($"Введите данные об {i + 1} сотруднике:");
        Console.Write("Введите имя сотрудника:");
        people[i].firstName = Console.ReadLine();
        Console.Write("Введите отчество сотрудника:");
        people[i].middleName = Console.ReadLine();
        Console.Write("Введите фамилию сотрудника:");
        people[i].lastName = Console.ReadLine();
        Console.Write("Введите должность сотрудника:");
        people[i].position = Console.ReadLine();
        Console.Write("Введите зарплату сотрудника:");
        people[i].pol = Console.ReadLine();
        Console.Write("Введите дату рождения сотрудника:");
        people[i].date = DateTime.Parse(Console.ReadLine());
    }
    foreach (Employee emp in people)
    {
        int year= now.Year - emp.date.Year;
        if (year > 9)
        {
            emp.Print(num);
            num++;
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
struct Employee
{
    public string firstName;
    public string middleName;
    public string lastName;
    public string position;
    public string pol;
    public DateTime date;
    public void Print(int num)
    {
        Console.WriteLine($"{num}){firstName} {middleName} {lastName}," +
            $"{position},{pol},{date.ToLongDateString()}");
    }
}