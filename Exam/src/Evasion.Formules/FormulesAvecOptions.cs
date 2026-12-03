namespace Evasion.Formules;

public class Assurance : IFormule
{
    private readonly IFormule _formule;

    public Assurance(IFormule formule) => _formule = formule;

    public string Description => _formule.Description + " + assurance";
    public int Nuits => _formule.Nuits;
    public int Voyageurs => _formule.Voyageurs;
    public decimal Prix() => Math.Round(_formule.Prix() * 1.04m, 2, MidpointRounding.AwayFromZero);
}

public class Transfert : IFormule
{
    private readonly IFormule _formule;

    public Transfert(IFormule formule) => _formule = formule;

    public string Description => _formule.Description + " + transfert aéroport";
    public int Nuits => _formule.Nuits;
    public int Voyageurs => _formule.Voyageurs;
    public decimal Prix() => _formule.Prix() + 40m * _formule.Voyageurs;
}

public class DemiPension : IFormule
{
    private readonly IFormule _formule;

    public DemiPension(IFormule formule) => _formule = formule;

    public string Description => _formule.Description + " + demi-pension";
    public int Nuits => _formule.Nuits;
    public int Voyageurs => _formule.Voyageurs;
    public decimal Prix() => _formule.Prix() + 22m * _formule.Nuits * _formule.Voyageurs;
}
