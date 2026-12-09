bool hasSuit = true;
int oxygenPercent = 44;
int pressure = 101;
bool alarmActive = false;

// TODO: Kombiner alle kravene i ett logisk uttrykk.
bool canOpenAirlock = (hasSuit)&& (oxygenPercent>=30)&&(pressure>90 && pressure<110)&&(!alarmActive);


if (canOpenAirlock)
{
    Console.WriteLine("ACCESS GRANTED");
}
else
{
    Console.WriteLine("ACCESS DENIED");
}
//hasSuit er true
// oxygenPercent er minst 30
// pressure er mellom 90 og 110, inklusive
// alarmActive er false
// Lag ett bool-uttrykk kalt canOpenAirlock og bruk deretter en if/else til å skrive ACCESS GRANTED eller ACCESS DENIED.
