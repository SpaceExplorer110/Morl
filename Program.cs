// See https://aka.ms/new-console-template for more information
string input;
Thread.Sleep(500);
Console.WriteLine("Morl:");
Thread.Sleep(500);
Console.WriteLine("Hi there! I'm Morl, your helpful virtual agent (in Beta), powered by Dotnet!");
Console.WriteLine("I can answer questions you have about absolutely anything.");
Console.WriteLine("Let's get started!");
Console.WriteLine();
while (true)
{
    Console.Write("How can Morl help you today: ");
    input = Console.ReadLine();
    Console.WriteLine("Morl is thinking...");
    Thread.Sleep(5000);
    Console.WriteLine("Morl: I don't know.");
    Console.WriteLine();
}