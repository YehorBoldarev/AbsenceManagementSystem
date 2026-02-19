using AbsenceManagementSystem.src;
using AbsenceManagementSystem.src.Enums;
using AbsenceManagementSystem.src.Interfaces;
using Microsoft.Extensions.DependencyInjection;

class Program
{
    static void Main(string[] args)
    {
        var services = Startup.Setup();

        var amsSystem = services.GetRequiredService<IAbsenceManagementSystem>();
        var employeeService = services.GetRequiredService<IEmployeeService>();

        #region Data Creation
        string[] firstNames = ["John", "Steven", "Miranda", "Stacy", "Kevin", "Laura"];
        string[] lastNames = ["Pork", "Lupo", "Cosgrowe", "Shaw", "McKusso", "Bottow"];

        Guid[] employeeIds = new Guid[6];
        
        for (int i = 0; i < firstNames.Length; i++)
        {
            employeeIds[i] = amsSystem.AddEmployee(firstNames[i], lastNames[i]);
        }

        for (int i = 0; i < employeeIds.Length; i++)
        {
            foreach(LeaveType leaveType in Enum.GetValues(typeof(LeaveType)))
            {
                int leavesCount = new Random().Next(1, 4);

                for (int l = 0; l < leavesCount; l++)
                {
                    int leaveDays = new Random().Next(2, 10);

                    employeeService.ReportLeave(
                        employeeIds[i], leaveType, 
                        DateTime.UtcNow.AddDays(-12), 
                        DateTime.UtcNow.AddDays(-10).AddDays(leaveDays));
                }

            }
        }
        #endregion

        #region Check Functionality
        Console.Write("\n");
        Console.WriteLine(amsSystem.GetGeneralReport());

        for (int i = 0; i < employeeIds.Length; i++)
        {
            Console.Write("\n");
            Console.WriteLine(amsSystem.GetTargetedReport(employeeIds[i]));
        }    
        #endregion

        #region Data Cleanup
        for (int i = 0; i < employeeIds.Length; i++)
        {
            services.GetRequiredService<IEmployeeRepository>().CascadeRemove(employeeIds[i]);
        }    
        #endregion
    }
}


