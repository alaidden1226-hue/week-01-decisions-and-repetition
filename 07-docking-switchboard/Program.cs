string[] testData={"NORTH","EAST","SERVICE","CLOSED","west","NorthWest"};

//string dockingCode = "SERVICE";

string instruction = "";

foreach(string dockingCode in testData)
{
    switch(dockingCode)
    {        
       case "NORTH":{instruction = "Dock at gate 1";break; }
       case "EAST":{instruction = "Dock at gate 2";break; }
       case "SERVICE":{instruction = "Dock at maintenance bay";break; }
       case "CLOSED":{instruction = "Hold position";break; }
       default:instruction = "Unknown docking code";break;
    }
    System.Console.WriteLine($"docking Code:{dockingCode},instruction:{instruction}");

}

// TODO: Bruk switch statement til å sette instruction.

//Console.WriteLine(instruction);


// NORTH → Dock at gate 1
// EAST → Dock at gate 2
// SERVICE → Dock at maintenance bay
// CLOSED → Hold position
// alt annet → Unknown docking code
