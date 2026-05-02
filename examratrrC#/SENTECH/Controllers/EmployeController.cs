public class EmployeController : Controller
{
    private readonly EmployeService _service;

    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public ActionResult Create(EmployeViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var emp = vm.ToEntity();

        // appel service
        return RedirectToAction("Index");
    }
}