public enum TypeContrat { CDI, CDD, Stage }

[Table("contrat")]
public class Contrat
{
    [Key]
    public int Id { get; set; }

    public TypeContrat TypeContrat { get; set; }

    public DateTime DateDebut { get; set; }

    public DateTime? DateFin { get; set; }

    public decimal SalaireBase { get; set; }

    public bool PeriodeEssai { get; set; }

    public int EmployeId { get; set; }
    public virtual Employe Employe { get; set; }
}