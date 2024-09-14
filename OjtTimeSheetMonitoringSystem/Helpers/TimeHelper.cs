namespace OjtTimeSheetMonitoringSystem.Helpers
{
    public static class TimeHelper
    {   
        public static string FormatHours(double paramHours)
        {
            int hours = (int)paramHours;
            int minutes = (int)((paramHours - hours) * 60);
            return $"{hours}:{minutes:D2}";
        }
    }
}
