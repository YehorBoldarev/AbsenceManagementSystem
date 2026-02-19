using AbsenceManagementSystem.src.Db.Models;

namespace AbsenceManagementSystem.src.Interfaces;

public interface IEmployeeRepository
{
    Guid AddEmployee(string name, string lastName);
    EmployeeModel GetEmployee(Guid employeeId);
    List<EmployeeModel> GetEmployees();
    void CascadeRemove(Guid employeeId);
}