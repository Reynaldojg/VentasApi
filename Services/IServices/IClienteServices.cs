using System;
using VentasApi.Models.DTOS.ClienteDTO;
using VentasApi.Operations;

namespace VentasApi.Services.IServices;

public interface IClienteServices
{
    Task<OperationResult<ICollection<ClienteDTO>>> GetAll();
    Task<OperationResult<ClienteDTO>> GetById(int id);
    Task<OperationResult<ClienteDTO>> Add(CrearClienteDTO dto);
    Task<OperationResult<ClienteDTO>> Update(int id, UpdateClienteDTO update);
    Task<OperationResult<ClienteDTO>> Delete(int id);
    Task<OperationResult<ClienteDTO>> Patch (int id, PatchClienteDTO patch);
}
