using System;

namespace VentasApi.Services.IServices;

// Registra en el historial (tabla AuditiEntities) cualquier cambio de cualquier entidad.
// Los services lo piden en su constructor y lo usan; no hace falta heredar nada.
public interface IAuditoriaService
{
    // antes/despues: el objeto (normalmente el DTO) como estaba antes y como quedó. null si no aplica.
    Task Registrar(string entidad, int entityId, string operacion, object? antes, object? despues);
}
