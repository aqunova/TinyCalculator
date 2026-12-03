Console.WriteLine("== Tiny Calculator ==");

Console.Write("Linker Operand: ");
if (int.TryParse(Console.ReadLine(), out int a) == false)
{
    Console.WriteLine("Das ist eine ungültige Zahl!");
    return;
}
Console.Write("Recher Operand: ");
if (int.TryParse(Console.ReadLine(), out int b) == false)
{
    Console.WriteLine("Das ist eine ungültige Zahl!");
    return;
}
Console.WriteLine($"{a} + {b} = {a + b}");


