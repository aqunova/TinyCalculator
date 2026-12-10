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
    Console.WriteLine($"Sum = {a} + {b} = {a + b}");
    Console.WriteLine($"Ext = {a} - {b} = {a - b}");
    Console.WriteLine($"Mul = {a} * {b} = {a * b}");
    Console.WriteLine($"Div = {a} / {b} = {a / b}");
}
string WriteWithColor(ConsoleColor color)
{
    Console.ForegroundColor = color;
    string input = Console.ReadLine();
    Console.ResetColor();
    return input;
}




