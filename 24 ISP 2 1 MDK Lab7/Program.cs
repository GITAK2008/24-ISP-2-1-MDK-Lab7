List<double> list1 = new List<double>();
double sum = 0;
for (int i = 0; i < 11; i++)
{
    double chis = 0;
    chis = double.Parse(Console.ReadLine());
    list1.Add(chis);
    sum += chis;
    Console.Write($"{list1[i]:F2} ");
}
int list1_count = list1.Count;
List<double> list2 = new List<double>();
foreach (int item in list1)
{
    if (item < (sum/list1_count))  
    {
        list2.Add(item);
        Console.Write($"{item:F2} ");
    }
}
double min = list2[0];
foreach (var item in list2)
{
    if (item < min)
    {
        min = item;
    }
}
Console.WriteLine($"Минимальный элемент массива:{min:F2}");