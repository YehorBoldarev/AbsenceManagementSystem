using AbsenceManagementSystem.src.Db.Models;
using AbsenceManagementSystem.src.Enums;
using AbsenceManagementSystem.src.Extensions;
using AbsenceManagementSystem.src.Interfaces;

namespace AbsenceManagementSystem.src.Db;

public class LeaveRepository: ILeaveRepository
{
    private readonly AmsContext _dbContext;

    public LeaveRepository(AmsContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Guid AddLeaveForEmployee(
        EmployeeModel employeeModel, 
        LeaveType leaveType, 
        DateTime startDate, 
        DateTime endDate)
    {
        LeaveModel data = new()
        {
            LeaveType = leaveType,
            StartDate = startDate,
            EndDate = endDate,
            Duration = DateTimeExtensions.GetWorkingDaysBetweenDates(startDate, endDate),
            Employee = employeeModel
        };

        var newEntity = _dbContext.Leaves.Add(data);
        _dbContext.SaveChanges();

        Guid createdGuid = newEntity.Entity.Id;

        return createdGuid;
    }

    public List<LeaveModel> GetLeavesByEmployee(Guid employeeId)
    {
        return _dbContext.Leaves
                .Where(l => l.EmployeeId == employeeId)
                .ToList();
    }

    public List<LeaveModel> GetLeavesByLeaveType(LeaveType leaveType)
    {
        return _dbContext.Leaves
                .Where(l => l.LeaveType == leaveType)
                .ToList();
    }
}