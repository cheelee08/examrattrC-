[Table("poste")]
public class Poste
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Intitule { get; set; }

    [Range(1,5)]
    public int NiveauHierarchique { get; set; }

    public decimal SalaireMin { get; set; }
    public decimal SalaireMax { get; set; }

    public virtual ICollection<Employe> Employes { get; set; }
}