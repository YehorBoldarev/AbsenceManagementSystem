namespace AbsenceManagementSystem.src.Interfaces;

public interface IReportGenerator
{
    string GenerateGeneralReport();

    string GenerateTargetedReport(Guid employeeId);

    string GetAvgLeaveStatistics();
}