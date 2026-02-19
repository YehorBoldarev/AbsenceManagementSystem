using System.ComponentModel;

namespace AbsenceManagementSystem.src.Enums;

public enum LeaveType
{
    [Description("Annual")]
    Annual,
    [Description("Sick")]
    Sick,
    [Description("Casual")]
    Casual
}