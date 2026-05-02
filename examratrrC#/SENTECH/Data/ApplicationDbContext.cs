public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext() : base("DefaultConnection") { }

    public DbSet<Departement> Departements { get; set; }
    public DbSet<Poste> Postes { get; set; }
    public DbSet<Employe> Employes { get; set; }
    public DbSet<Contrat> Contrats { get; set; }
    public DbSet<Evaluation> Evaluations { get; set; }
    public DbSet<Conge> Conges { get; set; }

    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("public");

        // Relations
        modelBuilder.Entity<Poste>()
            .HasRequired(p => p.Departement)
            .WithMany(d => d.Postes)
            .HasForeignKey(p => p.DepartementId);

        modelBuilder.Entity<Employe>()
            .HasOptional(e => e.Departement)
            .WithMany(d => d.Employes)
            .HasForeignKey(e => e.DepartementId);

        modelBuilder.Entity<Employe>()
            .HasOptional(e => e.Poste)
            .WithMany(p => p.Employes)
            .HasForeignKey(e => e.PosteId);

        modelBuilder.Entity<Contrat>()
            .HasRequired(c => c.Employe)
            .WithOptional(e => e.Contrat)
            .WillCascadeOnDelete(true);

        modelBuilder.Entity<Evaluation>()
            .HasRequired(ev => ev.Employe)
            .WithMany(e => e.Evaluations)
            .WillCascadeOnDelete(true);

        modelBuilder.Entity<Conge>()
            .HasRequired(c => c.Employe)
            .WithMany(e => e.Conges)
            .WillCascadeOnDelete(true);

        // Indexes
        modelBuilder.Entity<Employe>()
            .Property(e => e.Matricule)
            .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("IX_Matricule") { IsUnique = true }));

        modelBuilder.Entity<Employe>()
            .Property(e => e.Email)
            .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("IX_Email") { IsUnique = true }));

        base.OnModelCreating(modelBuilder);
    }
}