using ToyRobot_Console;

Console.WriteLine("------------------------------");
Console.WriteLine("TOY ROBOT Submission - Joel Gallagher");
Console.WriteLine("------------------------------");
Console.WriteLine();
Console.WriteLine();
Console.WriteLine("A: Manual Input");
Console.WriteLine("B: Predefined Commands.txt");
Console.WriteLine();

Console.Write("Select Option A or B: ");
var choice = Console.ReadKey().KeyChar.ToString().ToUpper();
Console.WriteLine();
Console.WriteLine();
Console.WriteLine("------------------------------");
if (choice == "A")
{
	ManualInput();
}
else if (choice == "B")
{
	PredefinedCommands();
}
else
{
	Console.WriteLine();
	Console.WriteLine("Invalid Option Selected - Exiting");
}

void ManualInput()
{
}

void PredefinedCommands()
{
	Console.WriteLine("Predefined Commands:");
	Console.WriteLine();

	var robot = new Robot();

	// load commands from Commands.txt
	var commands = System.IO.File.ReadAllLines("commands.txt");
	foreach (var command in commands)
	{
		Console.WriteLine("Command: " + command);
		robot.ProcessCommand(command);
	}
}