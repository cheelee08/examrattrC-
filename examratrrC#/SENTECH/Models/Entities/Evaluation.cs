[Table("evaluation")]
public class Evaluation
{
    [Key]
    public int Id { get; set; }

    public string Periode { get; set; }

    [Range(0,20)]
    public decimal Note { get; set; }

    public string Commentaire { get; set; }

    public DateTime DateEvaluation { get; set; }

    public int EmployeId { get; set; }
    public virtual Employe Employe { get; set; }
}