//5
// Student student = new Student("Ali", "Dushanbe", "IT", 2, 1500);
// Console.WriteLine(student);
// Staff staff = new Staff("John", "New York", "Harvard", 3000);
// Console.WriteLine(staff);

//6
// Animal cat = new Cat("Kitty");
// cat.Greets();
// Dog dog1 = new Dog("Rex");
// Dog dog2 = new Dog("Max");
// dog1.Greets();
// dog1.Greets(dog2);
// BigDog big1 = new BigDog("Boss");
// BigDog big2 = new BigDog("King");
// big1.Greets();
// big1.Greets(dog1);
// big1.Greets(big2);


//7
List<int> list = new List<int>() { 1, 0, 5, -4, 5, 10, -80, 24, 0, -4, 100, 24, 45, 6, -1 };
int max = list.Max();
Console.WriteLine("Максимальное число: " + max);
for (int i = 0; i < list.Count; i++)
{
    for (int j = i + 1; j < list.Count; j++)
    {
        if (list[i] == list[j])
        {
            list.RemoveAt(j);
            j--;
        }
    }
}
Console.WriteLine("Без повторений:");
foreach (var item in list)
{
    Console.Write(item + " ");
}
Console.WriteLine();
for (int i = 0; i < list.Count; i++)
{
    if (list[i] < 0) list[i] = 0;
}
Console.WriteLine("После замены отрицательных на 0:");
foreach (var item in list)
{
    Console.Write(item + " ");
}
Console.WriteLine();
list.Sort();
Console.WriteLine("Отсортированный список:");
foreach (var item in list)
{
    Console.Write(item + " ");
}
Console.WriteLine();
