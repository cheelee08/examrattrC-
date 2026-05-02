public class EmployeService
{
    private readonly IEmployeRepository _empRepo;

    public ServiceResult<bool> Create(Employe emp)
    {
        if (DateTime.Now.Year - emp.DateNaissance.Year < 18)
            return ServiceResult<bool>.Fail("Employé doit avoir 18 ans");

        _empRepo.Add(emp);
        return ServiceResult<bool>.Success(true);
    }
}