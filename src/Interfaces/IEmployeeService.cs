using AbsenceManagementSystem.src.Enums;

namespace AbsenceManagementSystem.src.Interfaces;

public interface IEmployeeService
{
    void ReportLeave(Guid employeeId, LeaveType leaveType, DateTime startDate, DateTime endDate);
}