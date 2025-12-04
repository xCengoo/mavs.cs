using System;
using System.Dynamic;
using System.Runtime.CompilerServices;
//Bassisklasse

public class Mitarbeiter
{
    //prtected Atrribut: Zugreifbar für die Kinder
    protected string Name { get; private set; }
    protected string Adresse;
    protected double Grundgehalt { get; set; }

    //Basiskostruktor: Initialisert die Basisattribute
    public Mitarbeiter(string name, string adresse, double grundgehalt)
    {
        this.Name = name;
        this.Adresse = adresse;
        this.Grundgehalt = grundgehalt;

    }

    //Getter-methode
    public string GetName()
    {
        return this.Name;
    }

    // geerbte Methode: Kann von den Unterklassen genutzt werden

    public void ZeigBasisDaten()
    {
        Console.WriteLine($"Name: {this.Name}, Adresse: {this.Adresse}");
    }

    //Virtual: Methode, die von Unterklassen überschrieben werden kann.
    public virtual double BerechneJahresbonus()
    {
        //Standart-Implementierung (z.b ein fester Betrag für alle)
        Console.WriteLine($"[{this.Name}]Nutzt Standardbonus");
        return 500.00;
    }

}

//erstelle eine Unterklasse 
public class Angestellter : Mitarbeiter //Vererbung durch Doppelpunkt
{

    //Konstruktor der Unterklasse
    //ist leer, da ich bereits alle Attribute in der Basisklasse initialisiere
    public Angestellter(string name, string adresse, double gehalt) : base(name, adresse, gehalt)
    { }

    //spezifische Methode 
    public void ZeigGehalt()
    {
        Console.WriteLine($"--- Daten von: {base.Name} ---");
        this.ZeigBasisDaten(); //ruft die geerbte Methode auf
        Console.WriteLine($"Jahresgehalt: {base.Grundgehalt}");
    }

    //OVERRIDE: Ersetzt die Implementierung der Basisklasse
    public override double BerechneJahresbonus()
    {
        Console.WriteLine($"[{base.Name}]Nutz die prozentuale Bonusberechnung (10%)");
        return base.BerechneJahresbonus() * 0.10;
    }
}


//zweite Unterklasse. Auszubildender
public class Auszubildender : Mitarbeiter
{

    //Konstruktor zur Iniitialisierung
    public Auszubildender(string name, string adresse, double grundgehalt) : base(name, adresse, grundgehalt)
    {
    }

    //Override: ersetzt die Implementierung der Basisklasse mit der Azubi Logik
    public override double BerechneJahresbonus()
    {
        Console.WriteLine($"[{base.Name}]Nutz die Azubi Bonusberechnung (5%)");
        return base.BerechneJahresbonus() * 0.05;
    }
}

//+++ Hauptprogramm +++
//
public class Program
{
    public static void Main(string[] args)
    {
        System.Console.WriteLine("--- Mitarbeiterverwaltung ---");

        //Instanziierung der Unterklasse
        Angestellter hans = new Angestellter("Hans Munster", "Musterweg 4, 03042 Cottbus", 65000);

        Console.WriteLine("\n--- Demonstartion des Verhaltens ---");

        //1. Aufruf der geerbten Methode
        Console.Write("\nGeerbten Basisdaten:");
        hans.ZeigBasisDaten();

        //2. Aufruf der spezifischen Methode (von Angestellter)
        Console.Write("\nAufruf spezifischer Details:");
        hans.ZeigGehalt();

        //im Hauptprogram wird eine Liste von Mitarbeitern erstellt die verschiedene
        //Objekttypen (Angestellter, Auszubildender) enthält.
        //Die Schleife ruft nur die Basismethode auf 

        //1. erstelle die Liste der Mitarbeiter, mit den verschieden Objekttypen
        List<Mitarbeiter> mitarbeiterListe = new List<Mitarbeiter>
        {
            new Mitarbeiter ("Max Mustermann", "Musterstrasse1, 12345 Musterstadt", 60000),
            new Angestellter ("Lisa Schmidt", "Glücksweg 12, 78342 Städtchen", 75000.0),
            new Auszubildender ("Tom Azubi", "Azubistrasse 3, 54321 Lehrstadt", 30000.0)

        };
        double gesamtBonus = 0;
        Console.WriteLine("--- Polymorphismus in Aktion: Aufruf von BerechneJahresbonus ---");

        //Schleife ruft für jedes Objekt die Methode BerechneJahresbonus() auf.
        //Das System entscehedet zur Laufzeit, welche Implementierung genutz wird.
        foreach (var m in mitarbeiterListe)
        {
            double bonus = m.BerechneJahresbonus();
            Console.WriteLine($"{m.GetName} erhält einen Bonus von: {bonus:C2}\n");
        }

        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Gesamtauszahlung aller Boni: {gesamtBonus:C2}");
    }
}