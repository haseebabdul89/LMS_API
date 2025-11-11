using Service.ViewModels.Activity;

namespace Service.logger
{
    public interface ILoggerService
    {
        void LogInfo(string message);
        void LogWarn(string message);
        void LogDebug(string message);
        void LogError(Exception ex, string message);
        void LogTrace(string message);
        void DBLog(ActivityLogModel activityModel);
    }
}
