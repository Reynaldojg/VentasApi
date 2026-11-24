using System;
using System.Text.Json;
using VentasApi.Operations;
using VentasApi.Repository.IRepository;
using VentasApi.Services.IServices;

namespace VentasApi.Services;

// Centraliza la auditoría: los services solo dicen QUÉ pasó, esta clase sabe CÓMO guardarlo.
// Si algún día se agrega el UserId (login), se cambia solo aquí.
public class AuditoriaService : IAuditoriaService
{
    private readonly IAuditiEntityRepository _auditRp;

    public AuditoriaService(IAuditiEntityRepository auditRp)
    {
        _auditRp = auditRp;
    }

    public async Task Registrar(string entidad, int entityId, string operacion, object? antes, object? despues)
    {
        await _auditRp.Add(new AuditiEntity
        {
            EntityName = entidad,
            EntityId = entityId,
            OperationType = operacion,
            // Convierte a JSON aquí, así cada service no tiene que hacerlo.
            OldValues = antes == null ? null : JsonSerializer.Serialize(antes),
            NewValues = despues == null ? null : JsonSerializer.Serialize(despues)
        });
    }
}
