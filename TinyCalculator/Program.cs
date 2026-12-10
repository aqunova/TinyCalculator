Console.WriteLine("== Tiny Calculator ==");
Console.WriteLine("Made by Faris Mehmedovic");
while (true)
{
    Console.Write("Linker Operand: ");
    if (double.TryParse(WriteWithColor(ConsoleColor.Red), out double a) == false)
    {
        Console.WriteLine("Das ist eine ungültige Zahl!");
        return;
    }

    Console.Write("Recher Operand: ");
    if (double.TryParse(WriteWithColor(ConsoleColor.Red), out double b) == false)
    {
        Console.WriteLine("Das ist eine ungültige Zahl!");
        return;
    }
    Console.WriteLine("Choose between Sum, Ext, Mul or Div (1-4)");
    if (double.TryParse(WriteWithColor(ConsoleColor.Red), out double c) == false)
    {
        Console.WriteLine("Das ist eine ungültige Zahl!");
        return;
    }
    switch (c)
    {
        case 1:
            Console.WriteLine($"Sum = {a} + {b} = {a + b}");
            break;
        case 2:
            Console.WriteLine($"Ext = {a} - {b} = {a - b}");
            break;
        case 3:
            Console.WriteLine($"Mul = {a} * {b} = {a * b}");
            break;
        case 4:
            if (b == 0)
            {
                Console.WriteLine("Divison through 0 not possible");
            }
            else
            {
                Console.WriteLine($"Div = {a} / {b} = {a / b}");
            }
            break;
        default:
            Console.WriteLine("Please choose correct (1-4");
            return;
    }
}
string WriteWithColor(ConsoleColor color)
{
    Console.ForegroundColor = color;
    string input = Console.ReadLine();
    Console.ResetColor();
    return input;
}




