using AracBakim.Entities.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.Business.Interfaces
{
    public interface IloggerService
    {
        void LogInfo(string message);
        void LogWarning(string message);
        void LogError(string message, Exception ex);
        void LogUpdate<T>(T oldValues, T newValues, AppUser performedBy);
        void LogDelete<T>(T deletedEntity, AppUser performedBy);
    }
}
