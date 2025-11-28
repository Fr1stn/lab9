Person[] arr = new Person[5];
for (int i = 0; i <= 4; i++)
{
    Console.WriteLine("Введите фамилию:");
    string A = Console.ReadLine();
    Console.WriteLine("Введите инициалы:");
    string B = Console.ReadLine();
    Console.WriteLine("Введите должность:");
    string C = Console.ReadLine();
    Console.WriteLine("Введите год поступления на работу:");
    int D = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Введите зарплату:");
    int E = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine(" ");
    arr[i] = new Person(A, B, C, D, E);
}
one(arr);
two(arr);
void one(Person[] people)
{
    Console.WriteLine("Введите минимальную заданную зарплату: ");
    int S = Convert.ToInt32(Console.ReadLine());
    foreach(Person one in people)
    {
        if (one.sal > S)
        {
            Console.WriteLine(one.name + " " + one.ini);
        }
    }
}
void two(Person[] people)
{
    Console.WriteLine("Введите заданную должность: ");
    string J = Console.ReadLine();
    foreach (Person one in people)
    {
        if (one.job == J)
        {
            Console.WriteLine(one.name + " " + one.ini);
        }
    }
}
class Person
{
    public string name;
    public string ini;
    public string job;
    public int year;
    public int sal;
    public Person(string NAME, string INITIALS, string JOB, int YEAR, int SALARY)
    {
        name = NAME;
        ini = INITIALS;
        job = JOB;
        year = YEAR;
        sal = SALARY;
    }
}