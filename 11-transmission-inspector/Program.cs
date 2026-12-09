string[] testData={"AB#CD##EF","CLEAR","###"};


foreach(string transmission in testData )
{
    int interferenceCount = 0;
  foreach (char c in transmission) if (c =='#'){interferenceCount++;}
    System.Console.WriteLine($"transmission={transmission}, interference Count:{interferenceCount}");

}
 


// TODO: Bruk foreach over transmission.

//Console.WriteLine($"Interference markers: {interferenceCount}");

// "AB#CD##EF" → 3
// "CLEAR" → 0
// "###" → 3
