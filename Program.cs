
//using System;
//using System.Collections.Generic;

//class Program
//{
//    // Завдання 1
//    static void DrawSquare(int size, char symbol)
//    {
//        for (int int1 = 0; int1 < size; int1++)
//        {
//            for (int int2 = 0; int2 < size; int2++)
//            {
//                Console.Write(symbol + " ");
//            }
//            Console.WriteLine();
//        }
//    }

//    // Завдання 2
//    static bool IsPalindrome(int number)
//    {
//        int original = number;
//        int reversed = 0;

//        while (number > 0)
//        {
//            int digit = number % 10;
//            reversed = reversed * 10 + digit;
//            number = number / 10;
//        }

//        return original == reversed;
//    }

//    // Завдання 3
//    static int[] FilterArray(int[] original, int[] filter)
//    {
//        List<int> result = new List<int>();

//        for (int int1 = 0; int1 < original.Length; int1++)
//        {
//            bool found = false;

//            for (int int2 = 0; int2 < filter.Length; int2++)
//            {
//                if (original[int1] == filter[int2])
//                {
//                    found = true;
//                    break;
//                }
//            }

//            if (!found)
//            {
//                result.Add(original[int1]);
//            }
//        }

//        return result.ToArray();
//    }

//    static void Main()
//    {
//        // Завдання 1
//        DrawSquare(5, '*');

//        // Завдання 2
//        Console.WriteLine(IsPalindrome(1221));

//        // Завдання 3
//        int[] original = { 1, 2, 6, -1, 88, 7, 6 };
//        int[] filter = { 6, 88, 7 };

//        int[] result = FilterArray(original, filter);

//        foreach (int int1 in result)
//        {
//            Console.Write(int1 + " ");
//        }
//    }
//}


// Завдання 4

//using System;

//class Website
//{
//    private string name;
//    private string path;
//    private string description;
//    private string ip;

//    public void Input()
//    {
//        Console.Write("Назва сайту: ");
//        name = Console.ReadLine();

//        Console.Write("Шлях до сайту: ");
//        path = Console.ReadLine();

//        Console.Write("Опис сайту: ");
//        description = Console.ReadLine();

//        Console.Write("IP-адреса: ");
//        ip = Console.ReadLine();
//    }

//    public void Show()
//    {
//        Console.WriteLine("Назва: " + name);
//        Console.WriteLine("Шлях: " + path);
//        Console.WriteLine("Опис: " + description);
//        Console.WriteLine("IP: " + ip);
//    }

//    public string GetName() { return name; }
//    public void SetName(string value) { name = value; }

//    public string GetPath() { return path; }
//    public void SetPath(string value) { path = value; }

//    public string GetDescription() { return description; }
//    public void SetDescription(string value) { description = value; }

//    public string GetIP() { return ip; }
//    public void SetIP(string value) { ip = value; }
//}


// Завдання 5

//using System;

//class Magazine
//{
//    private string name;
//    private int year;
//    private string description;
//    private string phone;
//    private string email;

//    public void Input()
//    {
//        Console.Write("Назва журналу: ");
//        name = Console.ReadLine();

//        Console.Write("Рік заснування: ");
//        year = Convert.ToInt32(Console.ReadLine());

//        Console.Write("Опис журналу: ");
//        description = Console.ReadLine();

//        Console.Write("Телефон: ");
//        phone = Console.ReadLine();

//        Console.Write("Email: ");
//        email = Console.ReadLine();
//    }

//    public void Show()
//    {
//        Console.WriteLine("Назва: " + name);
//        Console.WriteLine("Рік: " + year);
//        Console.WriteLine("Опис: " + description);
//        Console.WriteLine("Телефон: " + phone);
//        Console.WriteLine("Email: " + email);
//    }

//    public string GetName() { return name; }
//    public void SetName(string value) { name = value; }

//    public int GetYear() { return year; }
//    public void SetYear(int value) { year = value; }

//    public string GetDescription() { return description; }
//    public void SetDescription(string value) { description = value; }

//    public string GetPhone() { return phone; }
//    public void SetPhone(string value) { phone = value; }

//    public string GetEmail() { return email; }
//    public void SetEmail(string value) { email = value; }
//}


// Завдання 6

//using System;

//class Shop
//{
//    private string name;
//    private string address;
//    private string description;
//    private string phone;
//    private string email;

//    public void Input()
//    {
//        Console.Write("Назва магазину: ");
//        name = Console.ReadLine();

//        Console.Write("Адреса: ");
//        address = Console.ReadLine();

//        Console.Write("Опис магазину: ");
//        description = Console.ReadLine();

//        Console.Write("Телефон: ");
//        phone = Console.ReadLine();

//        Console.Write("Email: ");
//        email = Console.ReadLine();
//    }

//    public void Show()
//    {
//        Console.WriteLine("Назва: " + name);
//        Console.WriteLine("Адреса: " + address);
//        Console.WriteLine("Опис: " + description);
//        Console.WriteLine("Телефон: " + phone);
//        Console.WriteLine("Email: " + email);
//    }

//    public string GetName() { return name; }
//    public void SetName(string value) { name = value; }

//    public string GetAddress() { return address; }
//    public void SetAddress(string value) { address = value; }

//    public string GetDescription() { return description; }
//    public void SetDescription(string value) { description = value; }

//    public string GetPhone() { return phone; }
//    public void SetPhone(string value) { phone = value; }

//    public string GetEmail() { return email; }
//    public void SetEmail(string value) { email = value; }
//}


// Завдання 7

using System;

class Reservoir
{
    private float volume;
    private float currentVolume;
    private string material;

    // Конструктор тільки з об'ємом
    public Reservoir(float volume)
    {
        this.volume = volume;
        currentVolume = 0;
        material = "Невідомий";
    }

    // Конструктор з об'ємом і матеріалом
    public Reservoir(float volume, string material)
    {
        this.volume = volume;
        currentVolume = 0;
        this.material = material;
    }

    // Конструктор з усіма параметрами
    public Reservoir(float volume, string material, bool filled)
    {
        this.volume = volume;
        this.material = material;

        if (filled)
            currentVolume = volume;
        else
            currentVolume = 0;
    }

    // Заповнення резервуара
    public void Fill(float amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Некоректна кількість!");
        }
        else if (currentVolume + amount > volume)
        {
            Console.WriteLine("Переповнення резервуара!");
        }
        else
        {
            currentVolume += amount;
            Console.WriteLine("Резервуар заповнено.");
        }
    }

    // Спустошення резервуара
    public void Empty()
    {
        currentVolume = 0;
        Console.WriteLine("Резервуар спустошено.");
    }

    // Виведення інформації
    public void Show()
    {
        Console.WriteLine("Об'єм: " + volume);
        Console.WriteLine("Поточний об'єм: " + currentVolume);
        Console.WriteLine("Матеріал: " + material);
    }

    public float GetVolume() { return volume; }
    public void SetVolume(float value)
    {
        if (value > 0 && value >= currentVolume)
            volume = value;
    }

    public string GetMaterial() { return material; }
    public void SetMaterial(string value) { material = value; }

    public float GetCurrentVolume() { return currentVolume; }
}