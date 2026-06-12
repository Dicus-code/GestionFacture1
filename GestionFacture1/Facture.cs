using System;
public class Facture
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public double Montant { get; set; }

    public string Devise { get; set; }
    public string DelaiPaiement { get; set; }
    public string MoyenPaiement { get; set; }
    public string Observation { get; set; }
}

