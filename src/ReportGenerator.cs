using System.Text;
using AbsenceManagementSystem.src.Db.Models;
using AbsenceManagementSystem.src.Enums;
using AbsenceManagementSystem.src.Extensions;
using AbsenceManagementSystem.src.Interfaces;

namespace AbsenceManagementSystem.src;

public class ReportGenerator: IReportGenerator
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILeaveRepository _leaveRepository;

    public ReportGenerator(
        IEmployeeRepository employeeRepository,
        ILeaveRepository leaveRepository)
    {
        _employeeRepository = employeeRepository;
        _leaveRepository = leaveRepository;
    }

    public string GenerateGeneralReport()
    {
        var report = new StringBuilder();
        report.AppendLine($"Employee's leaves report from {DateTime.UtcNow.ToLongDateString()}\n");

        foreach(var employee in _employeeRepository.GetEmployees())
        {
            var leaves = _leaveRepository.GetLeavesByEmployee(employee.Id);

            if(leaves.Count == 0)
                continue;

            report.AppendLine($"Employee: {employee.FirstName} {employee.LastName}");

            report.Append($"Total: {FormatLeaveDuration(leaves.Sum(l => l.Duration))} ");

            report.AppendLine($"Breakdown: {GetBreakdownByLeaveType(leaves)}");
        }

        return report.ToString();
    }

    public string GenerateTargetedReport(Guid employeeId)
    {
        var employee = _employeeRepository.GetEmployee(employeeId);

        var report = new StringBuilder();
        report.AppendLine($"{employee.FirstName} {employee.LastName} leaves report from {DateTime.UtcNow.ToLongDateString()}\n");

        var leaves = _leaveRepository.GetLeavesByEmployee(employee.Id);

        if(leaves.Count == 0)
            report.AppendLine("There are no logged leaves for the employee");
        else
        {
            report.Append($"Total: {FormatLeaveDuration(leaves.Sum(l => l.Duration))} ");

            report.AppendLine($"Breakdown: {GetBreakdownByLeaveType(leaves)}");
        }

        return report.ToString();
    }

    public string GetAvgLeaveStatistics()
    {
        var report = new StringBuilder();

        foreach(LeaveType e in Enum.GetValues(typeof(LeaveType)))
        {
            var leaves = _leaveRepository.GetLeavesByLeaveType(e);

            if (leaves.Count == 0)
                continue;

            int avgDuration = leaves.Sum(l => l.Duration) / leaves.Count;

            report.AppendLine($"Average Leave Statistics for {e.GetDescription()} type");
            report.AppendLine($"Average Leave duration: {FormatLeaveDuration(avgDuration)}");
            report.AppendLine($"Total Leaves: {leaves.Count}");
            report.AppendLine($"The Longest Leave: {leaves.Max(l => l.Duration)}");
            report.AppendLine($"The Shortest Leave: {leaves.Min(l => l.Duration)}");
        }

        return report.ToString();
    }

    private string GetBreakdownByLeaveType(List<LeaveModel> leaves)
    {
        List<string> breakdownLeaves = [];

        foreach (LeaveType leaveType in leaves.Select(l => l.LeaveType).Distinct())
        {
            int aggregatedDuration = leaves.Where(l => l.LeaveType == leaveType).Sum(l => l.Duration);
            breakdownLeaves.Add($"{leaveType.GetDescription()}: {FormatLeaveDuration(aggregatedDuration)}");
        }

        return string.Join(", ", breakdownLeaves);
    }

    private string FormatLeaveDuration(int duration)
    {
        var formattedDuration = new StringBuilder();

        formattedDuration.Append($"{duration}d");

        return formattedDuration.ToString();
    }
}