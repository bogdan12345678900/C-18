// public enum BusinessProfile
// {
//     Marketing,
//     IT,
//     Finance,
//     Food,
//     Education,
//     Other
// }
//
// public class Employee
// {
//     public string FullName { get; set; } = "";
//     public string Position { get; set; } = "";
//     public string Phone { get; set; } = "";
//     public string Email { get; set; } = "";
//     public decimal Salary { get; set; }
//
//     public override string ToString()
//         => $"{FullName}, {Position}, Phone: {Phone}, Email: {Email}, Salary: {Salary}";
// }
//
// public class Firm
// {
//     public string Name { get; set; } = "";
//     public DateTime Founded { get; set; }
//     public BusinessProfile Profile { get; set; }
//     public string DirectorFullName { get; set; } = "";
//     public int EmployeesCount { get; set; }
//     public string Address { get; set; } = "";
//
//     public List<Employee> Employees { get; set; } = new();
//
//     public override string ToString()
//         => $"{Name} | Founded: {Founded:yyyy-MM-dd} | Profile: {Profile} | Director: {DirectorFullName} | Count: {EmployeesCount} | Address: {Address}";
// }
//
// public static class FirmExtensions
// {
//     public static bool NameContains(this Firm f, string word) =>
//         f.Name.Contains(word, StringComparison.OrdinalIgnoreCase);
//
//     public static bool InCity(this Firm f, string city) =>
//         f.Address.Contains(city, StringComparison.OrdinalIgnoreCase);
//
//     public static string DirectorSurname(this Firm f)
//     {
//         var parts = f.DirectorFullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
//         return parts.Length == 0 ? "" : parts[^1];
//     }
//
//     public static IEnumerable<Employee> AllEmployees(this IEnumerable<Firm> firms) =>
//         firms.SelectMany(x => x.Employees);
// }
//
// public class Program
// {
//     public static void Main()
//     {
//         var firms = SeedData();
//
//
//         PrintFirms(firms);
//         
//         var qAll = from f in firms select f;
//         var qFoodInName = from f in firms
//                           where f.Name.Contains("Food", StringComparison.OrdinalIgnoreCase)
//                           select f;
//         var qMarketing = from f in firms
//                          where f.Profile == BusinessProfile.Marketing
//         var qMarketingOrIT = from f in firms
//                              where f.Profile == BusinessProfile.Marketing || f.Profile == BusinessProfile.IT
//                              select f;
//         var qMore100 = from f in firms
//                        where f.EmployeesCount > 100
//                        select f;
//         var qRange100_300 = from f in firms
//                             where f.EmployeesCount >= 100 && f.EmployeesCount <= 300
//                             select f;
//         var qLondon = from f in firms
//                       where f.Address.Contains("London", StringComparison.OrdinalIgnoreCase)
//                       select f;
//         var qDirectorWhite = from f in firms
//                              let parts = f.DirectorFullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
//                              where parts.Length > 0 && parts[^1].Equals("White", StringComparison.OrdinalIgnoreCase)
//                              select f;
//         var qOlder2Years = from f in firms
//                            where (DateTime.Today - f.Founded).TotalDays > 365 * 2
//                            select f;
//         var qExactly123Days = from f in firms
//                               where (DateTime.Today - f.Founded).Days == 123
//                               select f;
//
//         PrintSection("1) Все фирмы", qAll);
//         PrintSection("2) В названии есть Food", qFoodInName);
//         PrintSection("3) Профиль Marketing", qMarketing);
//         PrintSection("4) Профиль Marketing или IT", qMarketingOrIT);
//         PrintSection("5) Сотрудников > 100", qMore100);
//         PrintSection("6) Сотрудников 100..300", qRange100_300);
//         PrintSection("7) Находятся в Лондоне", qLondon);
//         PrintSection("8) Фамилия директора White", qDirectorWhite);
//         PrintSection("9) Основаны > 2 лет назад", qOlder2Years);
//         PrintSection("10) Ровно 123 дня с основания", qExactly123Days);
//
//
//         
//         
//         var mAll = firms;
//
//         var mFoodInName = firms.Where(f => f.NameContains("Food"));
//
//         var mMarketing = firms.Where(f => f.Profile == BusinessProfile.Marketing);
//
//         var mMarketingOrIT = firms.Where(f => f.Profile is BusinessProfile.Marketing or BusinessProfile.IT);
//
//         var mMore100 = firms.Where(f => f.EmployeesCount > 100);
//
//         var mRange100_300 = firms.Where(f => f.EmployeesCount is >= 100 and <= 300);
//
//         var mLondon = firms.Where(f => f.InCity("London"));
//
//         var mDirectorWhite = firms.Where(f => f.DirectorSurname().Equals("White", StringComparison.OrdinalIgnoreCase));
//
//         var mOlder2Years = firms.Where(f => (DateTime.Today - f.Founded).TotalDays > 365 * 2);
//
//         var mExactly123Days = firms.Where(f => (DateTime.Today - f.Founded).Days == 123);
//
//         PrintSection("1) Все фирмы", mAll);
//         PrintSection("2) В названии есть Food", mFoodInName);
//         PrintSection("3) Профиль Marketing", mMarketing);
//         PrintSection("4) Профиль Marketing или IT", mMarketingOrIT);
//         PrintSection("5) Сотрудников > 100", mMore100);
//         PrintSection("6) Сотрудников 100..300", mRange100_300);
//         PrintSection("7) Находятся в Лондоне", mLondon);
//         PrintSection("8) Фамилия директора White", mDirectorWhite);
//         PrintSection("9) Основаны > 2 лет назад", mOlder2Years);
//         PrintSection("10) Ровно 123 дня с основания", mExactly123Days);
//         
//         
//         
//         
//         
//         var firmName = "Bright Marketing";
//         var firm = firms.FirstOrDefault(x => x.Name.Equals(firmName, StringComparison.OrdinalIgnoreCase));
//         if (firm != null)
//         {
//             Console.WriteLine($"\n-- Все сотрудники фирмы: {firm.Name} --");
//             PrintEmployees(firm.Employees);
//             decimal minSalary = 2500m;
//             var richEmployees = firm.Employees.Where(e => e.Salary > minSalary);
//             Console.WriteLine($"\n-- Сотрудники {firm.Name} с зарплатой > {minSalary} --");
//             PrintEmployees(richEmployees);
//         }
//         var managers = firms.AllEmployees()
//             .Where(e => e.Position.Equals("Manager", StringComparison.OrdinalIgnoreCase));
//         Console.WriteLine("\n-- Все сотрудники всех фирм с должностью Manager --");
//         PrintEmployees(managers);
//         var phone23 = firms.AllEmployees()
//             .Where(e => e.Phone.StartsWith("23", StringComparison.OrdinalIgnoreCase));
//         Console.WriteLine("\n-- Сотрудники, у которых телефон начинается с 23 --");
//         PrintEmployees(phone23);
//         var emailDi = firms.AllEmployees()
//             .Where(e => e.Email.StartsWith("di", StringComparison.OrdinalIgnoreCase));
//         Console.WriteLine("\n-- Сотрудники, у которых Email начинается с di --");
//         PrintEmployees(emailDi);
//         var nameLionel = firms.AllEmployees()
//             .Where(e => GetFirstName(e.FullName).Equals("Lionel", StringComparison.OrdinalIgnoreCase));
//         Console.WriteLine("\n-- Сотрудники, у которых имя Lionel --");
//         PrintEmployees(nameLionel);
//     }
//
//     private static string GetFirstName(string fullName)
//     {
//         var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
//         return parts.Length == 0 ? "" : parts[0];
//     }
//
//     private static void PrintFirms(IEnumerable<Firm> firms)
//     {
//         foreach (var f in firms)
//             Console.WriteLine(f);
//     }
//
//     private static void PrintEmployees(IEnumerable<Employee> employees)
//     {
//         var list = employees.ToList();
//         if (list.Count == 0)
//         {
//             Console.WriteLine("(нет)");
//             return;
//         }
//
//         foreach (var e in list)
//             Console.WriteLine(e);
//     }
//
//     private static void PrintSection(string title, IEnumerable<Firm> firms)
//     {
//         Console.WriteLine($"\n--- {title} ---");
//         var list = firms.ToList();
//         if (list.Count == 0)
//         {
//             Console.WriteLine("(нет)");
//             return;
//         }
//         foreach (var f in list)
//             Console.WriteLine(f);
//     }
//
//     private static List<Firm> SeedData()
//     {
//         var exactly123 = DateTime.Today.AddDays(-123);
//
//         return new List<Firm>
//         {
//             new Firm
//             {
//                 Name = "Bright Marketing",
//                 Founded = DateTime.Today.AddYears(-3).AddDays(-10),
//                 Profile = BusinessProfile.Marketing,
//                 DirectorFullName = "Alice White",
//                 EmployeesCount = 220,
//                 Address = "221B Baker Street, London",
//                 Employees = new List<Employee>
//                 {
//                     new Employee{ FullName="Lionel Stone", Position="Manager", Phone="231234", Email="di.lionel@bright.com", Salary=3200 },
//                     new Employee{ FullName="Diana Cross", Position="Designer", Phone="991122", Email="diana@bright.com", Salary=2100 },
//                     new Employee{ FullName="Mark Hill", Position="Manager", Phone="231999", Email="mark@bright.com", Salary=2800 },
//                 }
//             },
//             new Firm
//             {
//                 Name = "City Food Partners",
//                 Founded = DateTime.Today.AddYears(-1).AddDays(-40),
//                 Profile = BusinessProfile.Food,
//                 DirectorFullName = "Robert Green",
//                 EmployeesCount = 90,
//                 Address = "10 Oxford Street, London",
//                 Employees = new List<Employee>
//                 {
//                     new Employee{ FullName="Lionel King", Position="Cook", Phone="556677", Email="lionel@food.com", Salary=1800 },
//                     new Employee{ FullName="Dimitri Fox", Position="Manager", Phone="230001", Email="di.mitri@food.com", Salary=2600 },
//                 }
//             },
//             new Firm
//             {
//                 Name = "NextGen IT Solutions",
//                 Founded = DateTime.Today.AddYears(-5),
//                 Profile = BusinessProfile.IT,
//                 DirectorFullName = "Henry Black",
//                 EmployeesCount = 540,
//                 Address = "Main Road 5, Manchester",
//                 Employees = new List<Employee>
//                 {
//                     new Employee{ FullName="Sarah Connor", Position="Developer", Phone="451100", Email="sarah@nextgen.com", Salary=4000 },
//                     new Employee{ FullName="Dima White", Position="QA", Phone="231111", Email="dima@nextgen.com", Salary=2300 },
//                 }
//             },
//             new Firm
//             {
//                 Name = "Market&Tech Group",
//                 Founded = DateTime.Today.AddYears(-2).AddDays(-5),
//                 Profile = BusinessProfile.Marketing,
//                 DirectorFullName = "Tom Brown",
//                 EmployeesCount = 120,
//                 Address = "Sun Ave 3, Liverpool",
//                 Employees = new List<Employee>
//                 {
//                     new Employee{ FullName="Olivia Star", Position="Manager", Phone="778899", Email="olivia@mt.com", Salary=2900 },
//                 }
//             },
//             new Firm
//             {
//                 Name = "Foodie Lab",
//                 Founded = exactly123,
//                 Profile = BusinessProfile.IT,
//                 DirectorFullName = "Jack White",
//                 EmployeesCount = 150,
//                 Address = "7 King Street, London",
//                 Employees = new List<Employee>
//                 {
//                     new Employee{ FullName="Denis Ivy", Position="Support", Phone="239999", Email="di.denis@foodielab.com", Salary=2000 },
//                 }
//             }
//         };
//     }
//}



// class Program
// {
//     static void Main()
//     {
//         int[] numbers = { 121, 75, 81 };
//         var sortedDesc = numbers
//             .OrderByDescending(n => GetSumOfDigits(n))
//             .ToArray();
//         var sortedAsc = numbers
//             .OrderBy(n => GetSumOfDigits(n))
//             .ToArray();
//         Console.WriteLine("Исходный массив: " + string.Join(", ", numbers));
//         Console.WriteLine("По убыванию суммы: " + string.Join(", ", sortedDesc));
//         Console.WriteLine("По возрастанию суммы: " + string.Join(", ", sortedAsc));
//     }
//     static int GetSumOfDigits(int number)
//     {
//         int sum = 0;
//         number = Math.Abs(number);
//
//         while (number > 0)
//         {
//             sum += number % 10;
//             number /= 10;
//         }
//         return sum;
//     }
// }


// public class Device
// {
//     public string Name { get; set; }
//     public string Manufacturer { get; set; }
//     public decimal Price { get; set; }
//
//     public override string ToString() => $"{Name} ({Manufacturer}) - {Price}$";
// }
// public class DeviceManufacturerComparer : IEqualityComparer<Device>
// {
//     public bool Equals(Device x, Device y)
//     {
//         if (x == null || y == null) return false;
//         return x.Manufacturer == y.Manufacturer;
//     }
//
//     public int GetHashCode(Device obj)
//     {
//         return obj.Manufacturer?.GetHashCode() ?? 0;
//     }
// }
//
// class Program
// {
//     static void Main()
//     {
//         var comparer = new DeviceManufacturerComparer();
//         Device[] list1 = {
//             new Device { Name = "iPhone 15", Manufacturer = "Apple", Price = 999 },
//             new Device { Name = "Galaxy S24", Manufacturer = "Samsung", Price = 899 },
//             new Device { Name = "Pixel 8", Manufacturer = "Google", Price = 699 }
//         };
//         Device[] list2 = {
//             new Device { Name = "MacBook", Manufacturer = "Apple", Price = 1200 },
//             new Device { Name = "Mi 14", Manufacturer = "Xiaomi", Price = 500 }
//         };
//         var difference = list1.Except(list2, comparer);
//         var intersection = list1.Intersect(list2, comparer);
//         var union = list1.Union(list2, comparer);
//         Print("Разница (List1 - List2):", difference);
//         Print("Пересечение:", intersection);
//         Print("Объединение:", union);
//     }
//
//     static void Print(string title, IEnumerable<Device> items)
//     {
//         Console.WriteLine($"\n{title}");
//         foreach (var item in items) Console.WriteLine(item);
//     }
// }


// public class Phone
// {
//     public string Name { get; set; }
//     public string Manufacturer { get; set; }
//     public decimal Price { get; set; }
//     public DateTime ReleaseDate { get; set; }
//
//     public override string ToString() => 
//         $"{Name} [{Manufacturer}] - ${Price} (Выпуск: {ReleaseDate.ToShortDateString()})";
// }
//
// class Program
// {
//     static void Main()
//     {
//         Phone[] phones = {
//             new Phone { Name = "iPhone 15", Manufacturer = "Apple", Price = 999, ReleaseDate = new DateTime(2023, 9, 22) },
//             new Phone { Name = "Galaxy S21", Manufacturer = "Samsung", Price = 450, ReleaseDate = new DateTime(2021, 1, 29) },
//             new Phone { Name = "Redmi Note 12", Manufacturer = "Xiaomi", Price = 250, ReleaseDate = new DateTime(2022, 10, 27) },
//             new Phone { Name = "Pixel 7", Manufacturer = "Google", Price = 599, ReleaseDate = new DateTime(2022, 10, 13) },
//             new Phone { Name = "Nokia 3310", Manufacturer = "Nokia", Price = 50, ReleaseDate = new DateTime(2000, 9, 1) }
//         };
//         int totalCount = phones.Count();
//         int expensiveCount = phones.Count(p => p.Price > 100);
//         int midRangeCount = phones.Count(p => p.Price >= 400 && p.Price <= 700);
//         string searchBrand = "Apple";
//         int brandCount = phones.Count(p => p.Manufacturer == searchBrand);
//         var cheapestPhone = phones.MinBy(p => p.Price);
//         var expensivePhone = phones.MaxBy(p => p.Price);
//         var oldestPhone = phones.MinBy(p => p.ReleaseDate);
//         var newestPhone = phones.MaxBy(p => p.ReleaseDate);
//         double averagePrice = (double)phones.Average(p => p.Price);
//         Console.WriteLine($"Всего телефонов: {totalCount}");
//         Console.WriteLine($"Дороже $100: {expensiveCount}");
//         Console.WriteLine($"В диапазоне $400-$700: {midRangeCount}");
//         Console.WriteLine($"Кол-во телефонов {searchBrand}: {brandCount}");
//         Console.WriteLine($"\nСамый дешевый: {cheapestPhone}");
//         Console.WriteLine($"Самый дорогой: {expensivePhone}");
//         Console.WriteLine($"Самый старый: {oldestPhone}");
//         Console.WriteLine($"Самый новый: {newestPhone}");
//         Console.WriteLine($"\nСредняя цена: ${averagePrice:F2}");
// List<Phone> phones = new List<Phone>
// {
//     new Phone { Name = "iPhone 15", Manufacturer = "Apple", Price = 1200, ReleaseDate = new DateTime(2023, 9, 20) },
//     new Phone { Name = "S24 Ultra", Manufacturer = "Samsung", Price = 1300, ReleaseDate = new DateTime(2024, 1, 17) },
//     new Phone { Name = "Pixel 8", Manufacturer = "Google", Price = 700, ReleaseDate = new DateTime(2023, 10, 12) },
//     new Phone { Name = "Redmi 12", Manufacturer = "Xiaomi", Price = 200, ReleaseDate = new DateTime(2023, 6, 15) },
//     new Phone { Name = "Nokia G42", Manufacturer = "Nokia", Price = 250, ReleaseDate = new DateTime(2023, 6, 28) },
//     new Phone { Name = "Xperia 1 V", Manufacturer = "Sony", Price = 1100, ReleaseDate = new DateTime(2023, 5, 11) },
//     new Phone { Name = "3310", Manufacturer = "Nokia", Price = 50, ReleaseDate = new DateTime(2000, 9, 1) },
//     new Phone { Name = "Moto G", Manufacturer = "Motorola", Price = 150, ReleaseDate = new DateTime(2013, 11, 13) }
// };
//
// var top5Expensive = phones.OrderByDescending(p => p.Price).Take(5);
// var top5Cheapest = phones.OrderBy(p => p.Price).Take(5);
// var top3Oldest = phones.OrderBy(p => p.ReleaseDate).Take(3);
// var top3Newest = phones.OrderByDescending(p => p.ReleaseDate).Take(3);
//
// PrintGroup("ТОП-5 САМЫХ ДОРОГИХ:", top5Expensive);
// PrintGroup("ТОП-5 САМЫХ ДЕШЕВЫХ:", top5Cheapest);
// PrintGroup("ТОП-3 САМЫХ СТАРЫХ:", top3Oldest);
// PrintGroup("ТОП-3 САМЫХ НОВЫХ:", top3Newest);
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         string[] surnames = { "White", "Williams", "Walker", "Orange", "Young", "Wu", "Smith", "Gray" };
//         Console.WriteLine("Исходный массив: " + string.Join(", ", surnames));
//         Console.WriteLine(new string('-', 30));
//         bool allLongerThan3 = surnames.All(s => s.Length > 3);
//         Console.WriteLine($"Все фамилии > 3 символов: {allLongerThan3}");
//         bool allWithinRange = surnames.All(s => s.Length > 3 && s.Length < 10);
//         Console.WriteLine($"Все фамилии от 3 до 10 символов: {allWithinRange}");
//         bool anyStartsWithW = surnames.Any(s => s.StartsWith("W", StringComparison.OrdinalIgnoreCase));
//         Console.WriteLine($"Есть фамилия на 'W': {anyStartsWithW}");
//         bool anyEndsWithY = surnames.Any(s => s.EndsWith("Y", StringComparison.OrdinalIgnoreCase));
//         Console.WriteLine($"Есть фамилия, заканчивающаяся на 'Y': {anyEndsWithY}");
//         bool hasOrange = surnames.Contains("Orange");
//         Console.WriteLine($"Массив содержит 'Orange': {hasOrange}");
//         string firstLength6 = surnames.FirstOrDefault(s => s.Length == 6);
//         Console.WriteLine($"Первая фамилия длиной 6: {firstLength6 ?? "Не найдена"}");
//         string lastShort = surnames.LastOrDefault(s => s.Length < 15);
//         Console.WriteLine($"Последняя фамилия < 15 символов: {lastShort ?? "Не найдена"}");
//     }
// }