using System;
using System.Threading.Tasks;

//internal class Program

//{ //TASK 1
//    static void Main(string[] args)
//    {
//        // Declare variable to store name
//        string userName = "Aarohi";

//        // Declare variable to store lucky number
//        int luckyNumber = 7;

//        // Print using string interpolation
//        Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");
//    }

// TASK 2
//    class Circle
//{

//    public const double PI = 3.14;
//    public static double CalculateArea(double radius)
//    {
//        return PI * radius * radius;
//    }
//    public static double CalculatePerimeter(double radius)
//    {
//        return 2 * PI * radius;
//    }
//}

//internal class Program
//{
//    static void Main(string[] args)
//    {

//        Console.WriteLine("--- Task 2: Constants ---");


//        double radius = 5;
//        Console.WriteLine($"Area of circle: {Circle.CalculateArea(radius)}");
//        Console.WriteLine($"Perimeter of circle: {Circle.CalculatePerimeter(radius)}");
//    }
//}

//TASK 3
//internal class Program
//{
//    static void Main(string[] args)
//    {

//        byte myByte = 10;
//        short myShort = 2000;
//        int myInt = 100000;
//        long myLong = 9876543210;
//        float myFloat = 5.6f;
//        double myDouble = 9.99;
//        decimal myDecimal = 123.456m;
//        char myChar = 'A';
//        bool myBool = true;

//        int number = 42;
//        string numberAsString = number.ToString(); 

//        string value = "3.14";
//        double convertedDouble = Convert.ToDouble(value); 

//        Console.WriteLine($"byte value: {myByte}");
//        Console.WriteLine($"short value: {myShort}");
//        Console.WriteLine($"int value: {myInt}");
//        Console.WriteLine($"long value: {myLong}");
//        Console.WriteLine($"float value: {myFloat}");
//        Console.WriteLine($"double value: {myDouble}");
//        Console.WriteLine($"decimal value: {myDecimal}");
//        Console.WriteLine($"char value: {myChar}");
//        Console.WriteLine($"bool value: {myBool}");

//        Console.WriteLine($"Converted int to string: {numberAsString}");
//        Console.WriteLine($"Converted string '3.14' to double: {convertedDouble}");
//    }
//}
//TASK 4
//class Program
//{
//    static void Main(string[] args)
//    {
//        int[] favoriteNumbers = { 7, 21, 3, 14, 9 };

//        Array.Sort(favoriteNumbers);

//        Array.Reverse(favoriteNumbers);

//        Console.WriteLine("Numbers in descending order:");
//        for (int i = 0; i < favoriteNumbers.Length; i++)
//        {
//            Console.WriteLine(favoriteNumbers[i]);
//        }

//        int position = Array.IndexOf(favoriteNumbers, 14);
//        if (position != -1)
//        {
//            Console.WriteLine($"The number 14 is at position {position} in the array.");
//        }
//        else
//        {
//            Console.WriteLine("The number 14 is not in the array.");
//        }
//    }
//}
//TASK 5
//class Program
//{
//    static void Main(string[] args)
//    {
//        DateTime birthDate = new DateTime(2005, 6, 15); 

//        DateTime currentDate = DateTime.Now;

//        TimeSpan ageSpan = currentDate - birthDate;
//        int ageInYears = (int)(ageSpan.TotalDays / 365.25); 

//        Console.WriteLine($"Birthdate: {birthDate.ToShortDateString()}");
//        Console.WriteLine($"Current Date: {currentDate.ToShortDateString()}");
//        Console.WriteLine($"Age: {ageInYears} years");

//        DateTime newDate = birthDate.AddDays(10);
//        Console.WriteLine($"Birthdate + 10 days: {newDate.ToShortDateString()}");
//    }
//}
// TASK 6
//class Program
//{
//    static void Main(string[] args)
//    {
      
//        List<string> fruits = new List<string> { "Apple", "Mango", "Banana" };

      
//        fruits.Add("Orange");

     
//        fruits.Remove("Mango");

//        Console.WriteLine("Fruits in the list:");
//        foreach (string fruit in fruits)
//        {
//            Console.WriteLine(fruit);
//        }

//        Dictionary<int, string> fruitDictionary = new Dictionary<int, string>
//        {
//            {1, "Apple"},
//            {2, "Mango"},
//            {3, "Banana"}
//        };

     
//        fruitDictionary.Add(4, "Orange");

//        Console.WriteLine("\nFruits in the dictionary:");
//        foreach (KeyValuePair<int, string> entry in fruitDictionary)
//        {
//            Console.WriteLine($"ID: {entry.Key}, Name: {entry.Value}");
//        }
//    }
//}