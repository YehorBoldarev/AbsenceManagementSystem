namespace AbsenceManagementSystem.src.Interfaces;

public interface IAbsenceManagementSystem
{
    Guid AddEmployee(string firstName, string lastName);

    string GetGeneralReport();

    string GetTargetedReport(Guid employeeId);
}