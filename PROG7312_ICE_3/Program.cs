using System;
using System.Collections.Immutable;



LinkedList<string> ScriptManager = new LinkedList<string> ();

ScriptManager.AddFirst("12 The tale of Alex, the IT student-turned-digital-legend, is forever etched in the annals of Cybersphere, inspiring aspiring programmers to pursue their dreams.");
ScriptManager.AddLast("4 The Firewall Fortress looms ahead, its defenses formidable, but Alex's mastery of cybersecurity allows them to breach the walls with a series of perfectly timed hacks.");
ScriptManager.AddLast("2 Armed with a trusty keyboard and a digital sword, Alex enters the Coding Caverns, where bugs and glitches guard the treasures of programming wisdom.");
ScriptManager.AddLast("1 In the virtual realm of Cybersphere, our hero, Alex, a determined IT student, embarks on an epic quest for knowledge.");
ScriptManager.AddLast("7 Along the journey, Alex forges alliances with NPC coders, forming a guild known as \"Syntax Sentinels,\" united by their dedication to digital mastery.");
ScriptManager.AddLast("10 Victory is hard-won, but Alex's leadership and IT prowess lead to the defeat of the Malware Marauders, restoring peace to Cybersphere.");
ScriptManager.AddLast("11 Celebrated as a digital hero, Alex stands at the forefront of innovation, using the knowledge gained to create groundbreaking applications that shape the future of technology.");
ScriptManager.AddLast("9 In a climactic battle, Alex and the Syntax Sentinels engage in a virtual war, using complex algorithms and strategic thinking to outwit the Malware Marauders' schemes.");
ScriptManager.AddLast("5 Inside the fortress, a virtual reality riddle awaits – a puzzle that can only be solved by applying principles of encryption and decryption learned during countless late-night study sessions.");
ScriptManager.AddLast("6 Emerging victorious, Alex discovers the hidden Repository of the Ancients, a collection of long-lost IT texts rumored to contain the ultimate programming language.");
ScriptManager.AddLast("8 The guild faces its nemesis in the form of the Malware Marauders, a rival group aiming to spread chaos and disrupt the digital realm.");

var sortedScripts = ScriptManager
    .OrderBy(s => int.Parse(s.Split(' ')[0]))
    .ToList();

int index = 0; // start at first scene

while (true)
{
    Console.WriteLine($"\nCurrent Scene ({index + 1}/{sortedScripts.Count}):");
    Console.WriteLine(sortedScripts[index]);
    Console.WriteLine("\nCommands: Next | Prev | Add | Delete | ViewAll | Exit");
    Console.Write("Enter command: ");

    string? input = Console.ReadLine();
    if (input == null) continue;

    if (input.Equals("Next", StringComparison.OrdinalIgnoreCase))
    {
        if (index < sortedScripts.Count - 1)
            index++;
        else
            Console.WriteLine("⚠️ You’re already at the last scene!");
    }
    else if (input.Equals("Prev", StringComparison.OrdinalIgnoreCase))
    {
        if (index > 0)
            index--;
        else
            Console.WriteLine("⚠️ You’re already at the first scene!");
    }
    else if (input.Equals("Add", StringComparison.OrdinalIgnoreCase))
    {
        Console.Write("Enter scene number: ");
        if (int.TryParse(Console.ReadLine(), out int newNum))
        {
            Console.Write("Enter scene text: ");
            string? newText = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newText))
            {
                sortedScripts.Add($"{newNum} {newText}");
                sortedScripts = sortedScripts
                    .OrderBy(s => int.Parse(s.Split(' ')[0]))
                    .ToList();

                index = sortedScripts.FindIndex(s => s.StartsWith(newNum.ToString() + " "));
                Console.WriteLine("✅ Scene added!");
            }
        }
        else
        {
            Console.WriteLine("❌ Invalid number.");
        }
    }
    else if (input.Equals("Delete", StringComparison.OrdinalIgnoreCase))
    {
        Console.Write("Enter scene number to delete: ");
        if (int.TryParse(Console.ReadLine(), out int delNum))
        {
            string? sceneToRemove = sortedScripts.FirstOrDefault(s => s.StartsWith(delNum + " "));
            if (sceneToRemove != null)
            {
                sortedScripts.Remove(sceneToRemove);
                if (index >= sortedScripts.Count) index = sortedScripts.Count - 1;
                Console.WriteLine("🗑️ Scene deleted!");
            }
            else
            {
                Console.WriteLine("❌ Scene not found.");
            }
        }
    }
    else if (input.Equals("ViewAll", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("\n📜 Full Script:");
        Console.WriteLine("--------------------------------------------------");
        foreach (string scene in sortedScripts)
        {
            Console.WriteLine(scene + "\n");
        }
        Console.WriteLine("--------------------------------------------------");
    }
    else if (input.Equals("Exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Exiting story...");
        break;
    }
    else
    {
        Console.WriteLine("Unknown command. Type Next, Prev, Add, Delete, ViewAll, or Exit.");
    }
}