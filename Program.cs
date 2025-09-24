Console.WriteLine("Choose a Number between 1 and 7");
Console.WriteLine("1. Monday");
Console.WriteLine("2. Tuesday");
Console.WriteLine("3. Wednesday");
Console.WriteLine("4. Thursday");
Console.WriteLine("5. Friday");
Console.WriteLine("6. Saturday");
Console.WriteLine("7. Sunday");
Console.WriteLine();


Console.WriteLine(">> ");
string choice = Console.ReadLine();

string dayoftheweek;

switch (choice)
{
    default:
    case "1":
        dayoftheweek = "Aack! I hate Mondays";
        break;

    case "2":
        dayoftheweek = "It's Tuesday!";
        break;

    case "3":
        dayoftheweek = "Hump Daaaay!";
        break;

    case "4":
        dayoftheweek = "It's Thursday!";
        break;

    case "5":
        dayoftheweek = "TGIF";
        break;

    case "6":
        dayoftheweek = "It's the weekend!";
        break;
        
        case "7":
        dayoftheweek = "It's the weekend!";
        break;
}
Console.WriteLine($"{dayoftheweek}");