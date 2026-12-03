namespace Evasion.Formules;

// Une classe par combinaison d'options, par héritage. Chaque nouvelle option double le nombre de
// classes, et les calculs sont recopiés d'une classe à l'autre. À REFACTORER (partie D).

// + 4 % du séjour, arrondi au centime
public class FormuleAvecAssurance : SejourSimple
{
    public FormuleAvecAssurance(string destination, int nuits, int voyageurs, decimal prixParNuit)
        : base(destination, nuits, voyageurs, prixParNuit) { }

    public override string Description => base.Description + " + assurance";
    public override decimal Prix() => Math.Round(base.Prix() * 1.04m, 2, MidpointRounding.AwayFromZero);
}

// + 40 € par voyageur
public class FormuleAvecTransfert : SejourSimple
{
    public FormuleAvecTransfert(string destination, int nuits, int voyageurs, decimal prixParNuit)
        : base(destination, nuits, voyageurs, prixParNuit) { }

    public override string Description => base.Description + " + transfert aéroport";
    public override decimal Prix() => base.Prix() + 40m * Voyageurs;
}

// L'assurance, puis le transfert : les deux calculs ci-dessus, recopiés
public class FormuleAvecAssuranceEtTransfert : SejourSimple
{
    public FormuleAvecAssuranceEtTransfert(string destination, int nuits, int voyageurs, decimal prixParNuit)
        : base(destination, nuits, voyageurs, prixParNuit) { }

    public override string Description => base.Description + " + assurance + transfert aéroport";
    public override decimal Prix() => Math.Round(base.Prix() * 1.04m, 2, MidpointRounding.AwayFromZero) + 40m * Voyageurs;
}
