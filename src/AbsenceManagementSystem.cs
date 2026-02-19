using AbsenceManagementSystem.src.Interfaces;

namespace AbsenceManagementSystem.src;

public class AbsenceManagementSystem: IAbsenceManagementSystem
{
    private readonly IReportGenerator _reportGenerator;
    private readonly IEmployeeRepository _employeeRepository;

    public AbsenceManagementSystem(
        IReportGenerator reportGenerator,
        IEmployeeRepository employeeRepository
    )
    {
        _reportGenerator = reportGenerator;
        _employeeRepository = employeeRepository;
    }

    public Guid AddEmployee(string firstName, string lastName)
    {
        var createdId = _employeeRepository.AddEmployee(firstName, lastName);

        Console.WriteLine($"Employee {firstName} {lastName} has successfully created");

        return createdId;
    }

    public string GetGeneralReport()
    {
        return _reportGenerator.GenerateGeneralReport() + "\n" + _reportGenerator.GetAvgLeaveStatistics();
    }

    public string GetTargetedReport(Guid employeeId)
    {
        return _reportGenerator.GenerateTargetedReport(employeeId);
    }

}