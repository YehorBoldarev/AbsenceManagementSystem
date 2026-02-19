using AbsenceManagementSystem.src.Enums;
using AbsenceManagementSystem.src.Extensions;
using AbsenceManagementSystem.src.Interfaces;

namespace AbsenceManagementSystem.src;

public class EmployeeService: IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILeaveRepository _leaveRepository;

    public EmployeeService(
        IEmployeeRepository employeeRepository,
        ILeaveRepository leaveRepository
    )
    {
        _employeeRepository = employeeRepository;
        _leaveRepository = leaveRepository;
    }

    public void ReportLeave(
        Guid employeeId, 
        LeaveType leaveType, 
        DateTime startDate, 
        DateTime endDate)
    {
        var employeeData = _employeeRepository.GetEmployee(employeeId);
        _leaveRepository.AddLeaveForEmployee(employeeData, leaveType, startDate, endDate);

        Console.WriteLine($"{leaveType.GetDescription()} leave for {employeeData.FirstName} {employeeData.LastName} has successfully added");
    }
}