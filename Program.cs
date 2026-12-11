namespace ConsoleApp13
{
    internal class Program
    {
        static void Main(string[] args)
        {PrintHeader();
PrintHeader();
Console.WriteLine("Основная часть программы");
PrintFooter();

void PrintHeader() {
    Console.WriteLine("^_^");
    Console.WriteLine("Лабораторная работа №13");
    Console.WriteLine("Дата формирования отчёта: 11.12.2026");
    Console.WriteLine("0_0");
}

void PrintFooter() {
    Console.WriteLine(">_<");
    Console.WriteLine("   Конец программы");
    Console.WriteLine("X_X");
}


         void PrintStudentCard(string name, int age, string group) {
    Console.WriteLine($"Студент: {name}, возраст: {age}, группа: {group}");
}

PrintStudentCard("Егор", 18, "ИС-21");
PrintStudentCard("Валерия", 17, "ИС-22");



         double CalculateScholarship(double baseAmount, double bonusPercent) {
    return baseAmount + baseAmount * bonusPercent / 100;
}

bool IsEligibleForBonus(double averageGrade) {
    return averageGrade >= 4.5;
}

double studentGrade = 4.7;
double scholarship;

if (IsEligibleForBonus(studentGrade)) {
    scholarship = CalculateScholarship(2000, 15);
} else {
    scholarship = CalculateScholarship(2000, 0);
}

Console.WriteLine($"Итоговая стипендия: {scholarship}");




         double CalculateAverageGrade(int[] grades) {
    int sum = 0;
    foreach (int grade in grades) {
        sum += grade;
    }
    return (double)sum / grades.Length;
}

int CountFives(int[] grades) {
    int count = 0;
    foreach (int grade in grades) {
        if (grade == 5) {
            count++;
        }
    }
    return count;
}

int[] grades = { 4, 5, 3, 5, 4 };
double average = CalculateAverageGrade(grades);
int fives = CountFives(grades);

Console.WriteLine($"Средний балл: {average}");
Console.WriteLine($"Количество пятёрок: {fives}");




         
          class Program {
    static void Main() {
        Console.WriteLine(Add(2, 3));       // 5
        Console.WriteLine(Add(2.5, 3.5));   // 6.0
        Console.WriteLine(Add(2, 3, 4));    // 9
    }

    static int Add(int a, int b) {
        return a + b;
    }

    static double Add(double a, double b) {
        return a + b;
    }

    static int Add(int a, int b, int c) {
        return a + b + c;
    }
}


         void PrintDivider() {
    Console.WriteLine("------------------------------");
}

Console.WriteLine("Первый блок информации");
PrintDivider();
Console.WriteLine("Второй блок информации");
PrintDivider();
Console.WriteLine("Третий блок информации");




         void PrintPerson(string name, int age) {
    Console.WriteLine($"Имя: {name}, Возраст: {age}");
}

PrintPerson("Алексей", 20);
PrintPerson("Мария", 19);
PrintPerson("Иван", 21);

        }
    }
}
