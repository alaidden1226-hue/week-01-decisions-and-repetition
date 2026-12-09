
int[] DataTest={0, 19, 20, 49, 50, 79, 80, 130};

//int energy = 52;


string classification = "";

// TODO: Sett classification med if / else if / else.

foreach (int energy in DataTest)
{
    if (energy< 20 ) classification="Dormant";
    else if ( (energy>=20)&&(energy<=49) ) classification="Stable"; 
    else if( (energy>=50)&&(energy<=79) ) classification="Unstable";
    else if (energy>= 80 ) classification="Critical";

    Console.WriteLine($" enegry:{energy}  Classification: {classification}");
}

//under 20 → Dormant
//20–49 → Stable
//50–79 → Unstable
//80 eller mer → Critical

//Test minst 0, 19, 20, 49, 50, 79, 80, 130.

