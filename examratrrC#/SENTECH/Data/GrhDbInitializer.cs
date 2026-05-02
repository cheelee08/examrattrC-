public class GrhDbInitializer 
    : DropCreateDatabaseIfModelChanges<ApplicationDbContext>
{
    protected override void Seed(ApplicationDbContext context)
    {
        var dep1 = new Departement { Nom = "IT", Code = "IT01", Budget = 100000 };
        var dep2 = new Departement { Nom = "RH", Code = "RH01", Budget = 50000 };
        var dep3 = new Departement { Nom = "Finance", Code = "FIN01", Budget = 80000 };

        context.Departements.AddRange(new[] { dep1, dep2, dep3 });

        context.SaveChanges();
    }
}