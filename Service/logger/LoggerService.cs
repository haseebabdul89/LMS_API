using DataAccessLayer.Data;
using DataAccessLayer.Models;
using NLog;
using Service.ViewModels.Activity;
using ILogger = NLog.ILogger;

namespace Service.logger
{
    public class LoggerService : ILoggerService
    {
        private readonly LMSDbContext _cDbContext;
        private static ILogger logger = LogManager.GetCurrentClassLogger();
        public LoggerService(LMSDbContext dbContext)
        {
            _cDbContext = dbContext;
        }

        public void DBLog(ActivityLogModel activityModel)
        {
            if (activityModel != null)
            {
                var activityLog = new ActivityLog
                {
                    Type = activityModel.Type,
                    ResourceName = activityModel.ResourceName,
                    Activity = activityModel.Activity,
                    ParamList = activityModel.ParamList,
                    UserId = activityModel.UserId,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedBy = activityModel.UserId,
                    ModifiedBy = activityModel.UserId
                };

                _cDbContext.ActivityLogs.Add(activityLog);
                _cDbContext.SaveChanges();
            }

        }

        public void LogDebug(string message)
        {
            logger.Debug(message);

        }


        public void LogError(Exception ex, string message)
        {
            logger.Error(ex, message);
        }

        public void LogInfo(string message)
        {
            logger.Info(message);
        }

        public void LogTrace(string message)
        {
            logger.Trace(message);
        }

        public void LogWarn(string message)
        {
            logger.Warn(message);
        }
    }
}
