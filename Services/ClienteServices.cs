using System;
using VentasApi.Mapper;
using VentasApi.Models;
using VentasApi.Models.DTOS.ClienteDTO;
using VentasApi.Operations;
using VentasApi.Repository.IRepository;
using VentasApi.Services.IServices;

namespace VentasApi.Services;

public class ClienteServices : IClienteServices
{
    private readonly IClienteRepository _ClientRp;
    private readonly IAuditoriaService _Auditi;

    public ClienteServices(IClienteRepository clienteRp, IAuditoriaService auditi)
    {
        _ClientRp = clienteRp;
        _Auditi = auditi;
    }

    public async Task<OperationResult<ClienteDTO>> Add(CrearClienteDTO dto)
    {
        if(await _ClientRp.ExisteCedula(dto.Cedula))
            return OperationResult<ClienteDTO>.Failure("Ya existe un cliente con esa Cedula");
        
        if(await _ClientRp.ExisteEmail(dto.Email))
            return OperationResult<ClienteDTO>.Failure("Ya existe un cliente con ese Email");


        var cliente = dto.ToEntity();
        var resultado = await _ClientRp.Add(cliente);

        if(!resultado.IsSuccess)
            return OperationResult<ClienteDTO>.Failure(resultado.Message);
        
        await _Auditi.Registrar("Cliente", cliente.ID, "Agregar", null, cliente.ToDTO());

        return OperationResult<ClienteDTO>.Success(resultado.Data!.ToDTO());
        
    }

    public async Task<OperationResult<ClienteDTO>> Delete(int id)
    {
        var existe = await _ClientRp.GetById(id);
        if(!existe.IsSuccess)
            return OperationResult<ClienteDTO>.Failure(existe.Message);

        var cliente = existe.Data!;
        var valorAnterior = cliente.ToDTO();

        var resultado = await _ClientRp.Delete(cliente);
        if(!resultado.IsSuccess)
            return OperationResult<ClienteDTO>.Failure(resultado.Message);
        
        await _Auditi.Registrar("Cliente", cliente.ID, "Eliminar", valorAnterior, null);

        return OperationResult<ClienteDTO>.Success(resultado.Data!.ToDTO());
    }

    public async Task<OperationResult<ICollection<ClienteDTO>>> GetAll()
    {
       var resultado = await _ClientRp.GetAll();

       if(!resultado.IsSuccess)
            return OperationResult<ICollection<ClienteDTO>>.Failure(resultado.Message);
        
        return OperationResult<ICollection<ClienteDTO>>.Success(resultado.Data!.ToDTOListLINQ());
    }

    public async Task<OperationResult<ClienteDTO>> GetById(int id)
    {
        var resultado = await _ClientRp.GetById(id);

        if(!resultado.IsSuccess)
            return OperationResult<ClienteDTO>.Failure(resultado.Message);
        
        return OperationResult<ClienteDTO>.Success(resultado.Data!.ToDTO());
    }

    public async Task<OperationResult<ClienteDTO>> Patch(int id, PatchClienteDTO patch)
    {
        var existe = await _ClientRp.GetById(id);
        if(!existe.IsSuccess)
            return OperationResult<ClienteDTO>.Failure(existe.Message);
        
        var cliente = existe.Data!;

        if(cliente.Cedula != patch.Cedula && await _ClientRp.ExisteCedula(patch.Cedula))
         return OperationResult<ClienteDTO>.Failure("ya existe esa cedula");

        if(cliente.Email != patch.Email && await _ClientRp.ExisteEmail(patch.Email))
            return OperationResult<ClienteDTO>.Failure("ya existe ese email");
        var valorAnterior = cliente.ToDTO();

        cliente.PatchClienteEntity(patch);

        var resultado = await _ClientRp.Update(cliente);
        if(!resultado.IsSuccess)
            return OperationResult<ClienteDTO>.Failure(resultado.Message);
        
        await _Auditi.Registrar("Cliente", cliente.ID, "Actualizar", valorAnterior, cliente.ToDTO());

        return OperationResult<ClienteDTO>.Success(resultado.Data!.ToDTO());
    }

    public async Task<OperationResult<ClienteDTO>> Update(int id, UpdateClienteDTO update)
    {
        var existe = await _ClientRp.GetById(id);
        if(!existe.IsSuccess)
            return OperationResult<ClienteDTO>.Failure(existe.Message);
        
        var cliente = existe.Data!;

        if(cliente.Cedula != update.Cedula && await _ClientRp.ExisteCedula(update.Cedula))
         return OperationResult<ClienteDTO>.Failure("ya existe esa cedula");

        if(cliente.Email != update.Email && await _ClientRp.ExisteEmail(update.Email))
            return OperationResult<ClienteDTO>.Failure("ya existe ese email");
        var valorAnterior = cliente.ToDTO();

        cliente.UpdateEntity(update);

        var resultado = await _ClientRp.Update(cliente);
        if(!resultado.IsSuccess)
            return OperationResult<ClienteDTO>.Failure(resultado.Message);
        
        await _Auditi.Registrar("Cliente", cliente.ID, "Actualizar", valorAnterior, cliente.ToDTO());

        return OperationResult<ClienteDTO>.Success(resultado.Data!.ToDTO());
    }
}
