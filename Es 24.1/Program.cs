Quadrato quadrato = new Quadrato();

Console.WriteLine("Inserisci il lato del quadrato: ");
quadrato.Lato = float.Parse(Console.ReadLine());

Console.WriteLine ("La superficie del quadrato e': " + quadrato.CalcolaSuperficie(quadrato.Lato));

Console.WriteLine();

class Quadrato
{
    private float _lato;

    public float Lato
    {
        get { return _lato; }
        set { _lato = value; }
    }

    public float CalcolaSuperficie(float _lato)
    {
        return _lato * _lato;
    }
}