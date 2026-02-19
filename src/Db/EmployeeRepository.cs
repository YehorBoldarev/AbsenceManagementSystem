using AbsenceManagementSystem.src.Db.Models;
using AbsenceManagementSystem.src.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AbsenceManagementSystem.src.Db;

public class EmployeeRepository: IEmployeeRepository
{
    private readonly AmsContext _dbContext;

    public EmployeeRepository(AmsContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Guid AddEmployee(string name, string lastName)
    {
        EmployeeModel data = new()
        {
            FirstName = name,
            LastName = lastName
        };

        var newEntity = _dbContext.Employees.Add(data);
        _dbContext.SaveChanges();

        Guid createdGuid = newEntity.Entity.Id;

        return createdGuid;
    }

    public EmployeeModel GetEmployee(Guid employeeId)
    {
        return _dbContext.Employees
                .Where(e => e.Id == employeeId)
                .Single();
    }

    public List<EmployeeModel> GetEmployees()
    {
        return _dbContext.Employees.ToList();
    }

    public void CascadeRemove(Guid employeeId)
    {
        var toRemove = _dbContext.Employees
                        .Include(e => e.Leaves)
                        .Where(e => e.Id == employeeId)
                        .Single();

        _dbContext.Remove(toRemove);
        _dbContext.SaveChanges();
    }
}