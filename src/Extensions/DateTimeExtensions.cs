namespace AbsenceManagementSystem.src.Extensions;

public static class DateTimeExtensions
{
    public static int GetWorkingDaysBetweenDates(DateTime startDate, DateTime endDate)
    {
        int daysCount = 0;

        startDate = startDate.AddDays(1);

        while ((startDate - endDate).Days != 0)
        {
            if (startDate.DayOfWeek != DayOfWeek.Saturday && startDate.DayOfWeek != DayOfWeek.Sunday)    
                daysCount += 1;

            startDate = startDate.AddDays(1);
        }

        return daysCount;
    }
}