namespace AbsenceManagementSystem.src.Db.Models;

public class EmployeeModel
{
    public Guid Id {get; set;}

    public required string FirstName {get; set;}
    public required string LastName {get; set;}

    public List<LeaveModel> Leaves {get; set;} = new();
}