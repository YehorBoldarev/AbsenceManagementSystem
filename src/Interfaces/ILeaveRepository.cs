using AbsenceManagementSystem.src.Db.Models;
using AbsenceManagementSystem.src.Enums;

namespace AbsenceManagementSystem.src.Interfaces;

public interface ILeaveRepository
{
    Guid AddLeaveForEmployee(EmployeeModel employeeModel, LeaveType leaveType, DateTime startDate, DateTime endDate);
    List<LeaveModel> GetLeavesByEmployee(Guid employeeId);
    List<LeaveModel> GetLeavesByLeaveType(LeaveType leaveType);
}