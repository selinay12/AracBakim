using AracBakim.Business.Interfaces;
using AracBakim.Entities.Entity;
using Microsoft.Extensions.Logging;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ILogger = NLog.ILogger;

namespace AracBakim.Business.Concrets
{
    public class LoggerManager : IloggerService

    {
        private static ILogger logger = LogManager.GetCurrentClassLogger();
        public void LogInfo(string message)
        {
            logger.Info(message);
        }

        public void LogWarning(string message)
        {
            logger.Warn(message);
        }

        public void LogError(string message, Exception ex)
        {
            logger.Error(ex, message);
        }

        public void LogUpdate<T>(T oldValues, T newValues, AppUser performedBy)
        {
            
            var oldJson = System.Text.Json.JsonSerializer.Serialize(oldValues, new JsonSerializerOptions
            {
                WriteIndented = false,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            });

            var newJson = System.Text.Json.JsonSerializer.Serialize(newValues, new JsonSerializerOptions
            {
                WriteIndented = false,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            });

            logger.Info("Update işlemi. Kullanıcı: {0}, Eski: {1}, Yeni: {2}",
                performedBy.FullName, oldJson, newJson);
        }

        public void LogDelete<T>(T deletedEntity, AppUser performedBy)
        {
          
            var json = System.Text.Json.JsonSerializer.Serialize(deletedEntity, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = false,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            });

            logger.Warn("Delete işlemi. Kullanıcı: {0}, Silinen: {1}",
                performedBy.FullName, json);
        }
    }
}
