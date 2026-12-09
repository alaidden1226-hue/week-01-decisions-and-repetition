string[] dataTest={"RED","CRIMSON","SCARLET","AMBER","YELLOW","GREEN","Blue"};
string AlarmType="";


foreach (string signal in dataTest)
{
    switch (signal)
    {     
        case "RED" or "CRIMSON" or "SCARLET" :AlarmType="Evacuate deck";break;
        case "AMBER" or "YELLOW":AlarmType="Prepare crew";break;
        case "GREEN":AlarmType="No emergency";break;
        default:AlarmType="Unknown signal";break;

    }

    System.Console.WriteLine($"Signal:{signal} , Alarm Type:{AlarmType}");

}

// RED, CRIMSON, SCARLET → Evacuate deck
// AMBER, YELLOW → Prepare crew
// GREEN → No emergency
// andre verdier → Unknown signal

//string signal = "CRIMSON";

// TODO: Lag switch med kombinerte case-labels.

