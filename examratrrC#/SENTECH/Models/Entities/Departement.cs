[Table("departement")]
public class Departement
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required, StringLength(50, MinimumLength = 3)]
    [Column("nom")]
    public string Nom { get; set; }

    [Required, StringLength(6, MinimumLength = 3)]
    [Index(IsUnique = true)]
    [Column("code")]
    public string Code { get; set; }

    [Column("budget")]
    public decimal Budget { get; set; }

    public virtual ICollection<Employe> Employes { get; set; }
}