using Rest.Application.Config;
using Rest.Application.Ports;
using Rest.Domain.Entities;
using Rest.Domain.Repositories;
using System.Text.Json;

namespace Rest.Application.Services
{
    public class AuditServiceImpl : IAuditService
    {
        private readonly IAuditRepository _repository;
        public AuditServiceImpl(IAuditRepository auditRepository)
        {
            _repository = auditRepository;
        }

        public async Task Save(string Action, string TableName, string Detail, long RecordId, Object CurrentChange)
        {
            string json = JsonSerializer.Serialize(CurrentChange);
            Audit audit = new Audit(Action, TableName, Detail, RecordId, json);
            //audit.UserKey = UserLogin.Info.UserName;
            audit.UserKey = "SYSTEM";
            await _repository.Save(audit);
        }
    }
}
