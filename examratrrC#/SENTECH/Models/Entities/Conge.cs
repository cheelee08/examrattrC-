public enum TypeConge { Annuel, Maladie, Special }
public enum StatutConge { EnAttente, Accepte, Refuse }

[Table("conge")]
public class Conge
{
    [Key]
    public int Id { get; set; }

    public TypeConge TypeConge { get; set; }

    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }

    public StatutConge Statut { get; set; }

    public string Motif { get; set; }

    public int EmployeId { get; set; }
    public virtual Employe Employe { get; set; }
}