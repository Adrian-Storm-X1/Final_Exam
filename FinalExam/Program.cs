Question1();
Question2();
Question3();
Question4();
Question5();
Question6();
Question7();
Question8();
Question9();
Question10();
Question11();
Question12();
//Question13();
//Question14();
//Question15();



static void Question1()
{
    
    System.Console.WriteLine("Welcome to CSCI 1250!");
    System.Console.WriteLine("My motto is \"Practice makes progress\"");
    System.Console.WriteLine("Time to write some code.");
    System.Console.WriteLine("");
}

static void Question2()
{
    string item = "Notebook";
    int quantity = 3;
    double price = 2.49;
    string stock = "True";
    Console.WriteLine($"Item: {item}");
    Console.WriteLine($"Quantity: {quantity}");
    Console.WriteLine($"Price: {price}");
    Console.WriteLine($"In stock: {stock}");
}

static void Question3()
{
    Console.Write("What is your name?: ");
    string name = Console.ReadLine();
    Console.Write("How old are you?: ");
    int age = int.Parse(Console.ReadLine());
    age = age + 1;
    Console.WriteLine($"Hello, {name}! Next year you will be {age}.");
}

static void Question4()
{
    Console.Write("First Whole number: ");
    int firstNumber = int.Parse(Console.ReadLine());
    Console.Write("Second whole number: ");
    int secondNumber = int.Parse(Console.ReadLine());
    int add = firstNumber + secondNumber;
    int sub = firstNumber - secondNumber;
    int times = firstNumber * secondNumber;
    int div = firstNumber / secondNumber;
    int remain = firstNumber % secondNumber;
    Console.WriteLine($"{firstNumber} + {secondNumber} = {add}");
    Console.WriteLine($"{firstNumber} - {secondNumber} = {sub}");
    Console.WriteLine($"{firstNumber} * {secondNumber} = {times}");
    Console.WriteLine($"{firstNumber} / {secondNumber} = {div}");
    Console.WriteLine($"{firstNumber} % {secondNumber} = {remain}");

}

static void Question5()
{
    Console.Write("Radius of the circle: ");
    int radius = int.Parse(Console.ReadLine());
    double area = Math.PI * Math.Pow(radius,2);
    area = Math.Round(area, 2);
    Console.WriteLine($"Area: {area}");
}

static void Question6()
{

    Console.Write("Enter your score: ");
    int score = int.Parse(Console.ReadLine());
 
    if (score < 60)
    {
        Console.WriteLine("Your grade is F.");
    }
    else if (score >= 60 && score < 70)
    {
        Console.WriteLine("Your grade is D.");
    }
    else if (score >= 70 && score < 80)
    {
        Console.WriteLine(" Your grade is C.");
    }  
    else if (score >= 80 && score < 90)
    {
        Console.WriteLine("Your grade is B.");
    }  
    else if (score >= 90 && score < 100)
    {
        Console.WriteLine("Your grade is A.");
    }
}

static void Question7()
{

    Console.Write("Enter your age: ");
    int age = int.Parse(Console.ReadLine());

    if (age > 12 && age < 20)
    {
        Console.WriteLine("You are a teenager.");
        Console.WriteLine("You pay the regular ticket price.");
    }
    else if(age < 12 || age >= 65 )
    {
        Console.WriteLine("You are not a teenager.");
        Console.WriteLine("You get the discount ticket price.");
    }
}

static void Question8()
{
    int attempts = 1;
    Console.Write("Enter the magic word: ");
    string end = Console.ReadLine();
    while (end != "please")
    {
       
        Console.Write("Try again: ");
        end = Console.ReadLine();
        attempts = attempts + 1;
    }
    Console.WriteLine($"Correct! It took you {attempts} attempts.");
}

static void Question9()
{
    int count = 0;
    Console.Write("Enter a positive whole number: ");
    int number = int.Parse(Console.ReadLine());
    int amount = number + 1;
    for (int i = 0; i < amount ; i++)
    {
        count = count + i;
    }
    Console.WriteLine($"The sum of the numbers from 1 to {number} is {count}.");
}

static void Question10()
{
    string end = "";
    do
    {
        Console.Write("Enter a number: ");
        double number = Convert.ToDouble(Console.ReadLine());
        double newNumber = number * 2;
        Console.WriteLine($"{number} doubled is {newNumber}.");
        number = 0;
        newNumber = 0;
        Console.Write("Go again? (y/n): ");
        end = Console.ReadLine();
    }
    while(end != "n");
    Console.WriteLine("Goodbye!");
}

static void Question11()
{
    string asterisk = "*";
    Console.Write("How many rows? ");
    int rows = int.Parse(Console.ReadLine());
    for (int i = 0; i < rows ; i++)
    {
        Console.WriteLine("");
        for (int j = 0; j < i + 1 ; j++)
        {
            Console.Write(asterisk);
        }
    }
}

static void Question12()
{
    CelsiustoFahrenheit();
    static void CelsiustoFahrenheit()
    {
        Console.Write("Temperature in Celsius: ");
        double temp = Convert.ToDouble(Console.ReadLine());
        double tempF = temp * 9 / 5 + 32;
        Console.WriteLine($"{temp} Celsius is {tempF} Fahrenheit.");
    }
}

//static void Question13()
// {   
//     for (int i = 0; i < 5 ; i++)
//     {
//         Console.Write($"Enter number {i}: ");
//         int num1 = int.Parse(Console.ReadLine());

//     }
//     int[] num_array = {num1, num2, num3, num4, num5};
// }

// static void Question14()
// {
//     Console.Write("Enter a word: ");
//     string word = Console.ReadLine();
//     int length = word.Length;
//     string up = word.ToUpper;
//     string first = word.ToUpper()[];
//     Console.WriteLine($"Length: {length}");
//     Console.WriteLine("Uppercase: {up}");
// }
