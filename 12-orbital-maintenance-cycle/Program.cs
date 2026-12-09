

for (int cycle = 1; cycle <= 30; cycle++)
{
    string result="";
    if ((cycle%4==0 )&&(cycle%6==0 ))
    {
      result="FULL SERVICE";
    }
    else if(cycle%4==0 )
    {
        result="FILTER CHECK";

    } else if(cycle%6==0)
    {
        result="THRUSTER CHECK";

    }else
    {
        result="ok";
    }


    
    System.Console.WriteLine ($"Cycle Number:{cycle},Result:{result}");
  
    // TODO: Skriv riktig resultat for cycle.
}

/* Et vedlikeholdssystem kjører 30 omløpssykluser. For hver syklus skal ett av disse resultatene skrives:

delelig med både 4 og 6 → FULL SERVICE
ellers delelig med 4 → FILTER CHECK
ellers delelig med 6 → THRUSTER CHECK
ellers → selve syklusnummeret
Krav:

Bruk én løkke fra 1 til 30.
Bruk % for divisibilitet.
Sjekk den mest spesifikke regelen først.
Dette er en oppgave på samme resonneringsnivå som FizzBuzz, men med et annet domene.

 */
