Console.WriteLine("Enter Your Number");
String Number = Console.ReadLine();
switch (Number)
{
    case "1":
        Console.WriteLine("Saturday");
        break;
    case "2":
        Console.WriteLine("Sunday");
        break;
    case "3":
        Console.WriteLine("Monday");
        break;
    case "4":
        Console.WriteLine("Tuesday");
        break;
    case "5":
        Console.WriteLine("Wednesday");
        break;
    case "6":
        Console.WriteLine("Thursday");
        break;
    case "7":
        Console.WriteLine("Friday");
        break;
    default:
        Console.WriteLine("invalid number");
        break;
}
Console.WriteLine(" Enter Number Of The Month ");
String Months = Console.ReadLine();
switch (Months)
{
    case "1":
    case "3":
    case "5":
    case "7":
    case "8":
    case "10":
    case "12":
        Console.WriteLine($"31 Days In The Month");
        break;
    case "4":
    case "6":
    case "9":
    case "11":
        Console.WriteLine("30 Days In The Month");
        break;
    case "2":
        Console.WriteLine("28 Days In The Month");
        break;
    default:
        Console.WriteLine("Invalid Input");
        break;

}
