using System.ComponentModel.DataAnnotations.Schema;
using AbsenceManagementSystem.src.Enums;

namespace AbsenceManagementSystem.src.Db.Models;

public class LeaveModel
{
    public Guid Id {get; set;}

    public LeaveType LeaveType {get; set;}
    public DateTime StartDate {get; set;}
    public DateTime EndDate {get; set;}
    [Column("Duration (days)")]
    public int Duration {get; set;}

    public Guid EmployeeId {get; set;}
    public EmployeeModel Employee {get; set;} = null!;
}