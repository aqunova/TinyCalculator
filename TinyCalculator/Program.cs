Console.WriteLine("== Tiny Calculator ==");
Console.WriteLine("Made by Faris Mehmedovic");

while(true)
{
    
    Console.Write("Linker Operand: ");
    if (int.TryParse(WriteWithColor(ConsoleColor.Red), out int a) == false)
    {
        Console.WriteLine("Das ist eine ungültige Zahl!");
        return;
    }
    Console.Write("Recher Operand: ");
    if (int.TryParse(WriteWithColor(ConsoleColor.Red), out int b) == false)
    {
        Console.WriteLine("Das ist eine ungültige Zahl!");
        return;
    }
    Console.WriteLine($"{a} + {b} = {a + b}");
}
string WriteWithColor(ConsoleColor color)
{   
    Console.ForegroundColor = color;
    string input = Console.ReadLine();
    Console.ResetColor();
    return input;
}





