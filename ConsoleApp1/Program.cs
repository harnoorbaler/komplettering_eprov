
static void villains ()
{
    
string[] villainname = ["Bowser", "Doctor Robotnik", "King Krool", "Dr Wily", "Sephiroth", "Ganon", "Captain LeChuck"];



Console.WriteLine("Skriv en siffra mellan 5 och 15");
string nummer = Console.ReadLine();
int siffra;
bool lyckad = int.TryParse(nummer, out siffra);


    if(siffra == 5)
    {
        Console.WriteLine(villainname[0]);
        Console.WriteLine(villainname[5]);

    }
    if(siffra == 6 || siffra == 7)
    {
        Console.WriteLine(villainname[0]);
         Console.WriteLine(villainname[5]);
          Console.WriteLine(villainname[3]);
    }
    if (siffra == 8)
    {
        Console.WriteLine(villainname[0]);
        Console.WriteLine(villainname[5]);
        Console.WriteLine(villainname[3]);
    }
    if(siffra == 9)
    {
        Console.WriteLine(villainname[0]);
        Console.WriteLine(villainname[5]);
        Console.WriteLine(villainname[3]);
        Console.WriteLine(villainname[2]);
        Console.WriteLine(villainname[4]);
    }
    if(siffra == 10)
    {
        Console.WriteLine(villainname[0]);
        Console.WriteLine(villainname[5]);
        Console.WriteLine(villainname[3]);
        Console.WriteLine(villainname[2]);
        Console.WriteLine(villainname[4]);

    }
    if(siffra == 11)
    {
        Console.WriteLine(villainname[0]);
        Console.WriteLine(villainname[5]);
        Console.WriteLine(villainname[3]);
        Console.WriteLine(villainname[2]);
        Console.WriteLine(villainname[4]);
    }
    if(siffra == 12)
    {
        Console.WriteLine(villainname[0]);
        Console.WriteLine(villainname[5]);
        Console.WriteLine(villainname[3]);
        Console.WriteLine(villainname[2]);
        Console.WriteLine(villainname[4]);
    }
    if(siffra == 13)
    {
        Console.WriteLine(villainname[0]);
        Console.WriteLine(villainname[5]);
        Console.WriteLine(villainname[3]);
        Console.WriteLine(villainname[2]);
        Console.WriteLine(villainname[4]);
    }
    if(siffra == 14)
    {
        Console.WriteLine(villainname[0]);
        Console.WriteLine(villainname[5]);
        Console.WriteLine(villainname[3]);
        Console.WriteLine(villainname[2]);
        Console.WriteLine(villainname[4]);
        Console.WriteLine(villainname[1]);
        Console.WriteLine(villainname[6]);
    }

if(siffra == 15)
    {
        Console.WriteLine(villainname[0]);
        Console.WriteLine(villainname[5]);
        Console.WriteLine(villainname[3]);
        Console.WriteLine(villainname[2]);
        Console.WriteLine(villainname[4]);
        Console.WriteLine(villainname[1]);
        Console.WriteLine(villainname[6]);
    }
Console.ReadKey();
}