int signalStrength = 50;

string status="";

if (signalStrength >= 70)
{
     status = "STRONG";
}
else
{
     status = "WEAK";
}

Console.WriteLine(status); // status finnes ikke her


// TODO: Lag en løsning der status kan brukes etter if/else.


Console.WriteLine($"Signal status: {status}");

/* Deklarer status på et sted der den kan brukes både inne i grenene og etterpå.
Sett den til STRONG når signalet er minst 70, ellers WEAK.
Skriv status etter if/else-blokken.
 */
