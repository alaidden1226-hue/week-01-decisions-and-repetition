

int[] EnergyDataTest={39,40,55,70,71};
//int energy = 55;

// TODO: Energy må være mellom 40 og 70, inklusive.
//bool isStable = (energy>40) && (energy<70);

//Console.WriteLine($"Reactor stable: {isStable}");

Console.WriteLine("----- test------");
foreach(int energy in EnergyDataTest)
{
    bool isStableTest = (energy>40) && (energy<70);
    Console.WriteLine($"Test({energy}) :Reactor stable: {isStableTest}");
}
