namespace OjtTimeSheetMonitoringSystem.Services
{
    public interface IAttendanceService
    {
        double GetAccumulatedHours(int OjtId);

        double GetRemainingHours(int OjtId);
    }
}
