using System;
using VentasApi.Mapper;
using VentasApi.Models.DTOS.CategoriaDTO;
using VentasApi.Operations;
using VentasApi.Repository.IRepository;
using VentasApi.Services.IServices;

namespace VentasApi.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _CategoriaRp;
    // La auditoría ahora es un service aparte que se inyecta (antes era el repository + un método privado).
    private readonly IAuditoriaService _auditoria;

    public CategoriaService(ICategoriaRepository categoriaRp, IAuditoriaService auditoria)
    {
        _CategoriaRp = categoriaRp;
        _auditoria = auditoria;
    }
    public async Task<OperationResult<CategoriaDTO>> Add(CrearCategoriaDTO dto)
    {
       if(await _CategoriaRp.ExisteNombre(dto.Nombre))
            return OperationResult<CategoriaDTO>.Failure("Ya existe una categoria con ese nombre");

        var categoria = dto.ToEntity();
        var resultado = await _CategoriaRp.Add(categoria);

        if(!resultado.IsSuccess)
            return OperationResult<CategoriaDTO>.Failure(resultado.Message);

        await _auditoria.Registrar("Categoria", categoria.ID, "Agregar", null, categoria.ToDTO());

        return OperationResult<CategoriaDTO>.Success(resultado.Data!.ToDTO());
    }

    public async Task<OperationResult<CategoriaDTO>> Delete(int id)
    {
       var existe = await _CategoriaRp.GetById(id);
        if(!existe.IsSuccess)
            return OperationResult<CategoriaDTO>.Failure(existe.Message);

        // tomamos la categoría que ya existe y los borramos
        var categoria = existe.Data!;
        var valorAnterior = categoria.ToDTO();//guarda la informacion vieja

        var resultado = await _CategoriaRp.Delete(categoria);
        if(!resultado.IsSuccess)
            return OperationResult<CategoriaDTO>.Failure(resultado.Message);

        await _auditoria.Registrar("Categoria", categoria.ID, "Eliminar", valorAnterior, null);

        return OperationResult<CategoriaDTO>.Success(resultado.Data!.ToDTO());

    }

    public async Task<OperationResult<ICollection<CategoriaDTO>>> GetAll()
    {
        var resultado =  await _CategoriaRp.GetAll();

        if(!resultado.IsSuccess)
            return OperationResult<ICollection<CategoriaDTO>>.Failure(resultado.Message);

        return OperationResult<ICollection<CategoriaDTO>>.Success(resultado.Data!.ToDTOListLINQ());

    }

    public async Task<OperationResult<CategoriaDTO>> GetById(int id)
    {
        //1. Pedirle la entidad al repository
        var resultado = await _CategoriaRp.GetById(id);

        //2. Si fallo, propagar el error(mismo mensaje)
        if(!resultado.IsSuccess)
            return OperationResult<CategoriaDTO>.Failure(resultado.Message);

        //3. Convertir entidad => DTO y devolverlo
        return OperationResult<CategoriaDTO>.Success(resultado.Data!.ToDTO());
    }

    public async Task<OperationResult<CategoriaDTO>> Update(int id, UpdateCategoriaDTO update)
    {
        var existe = await _CategoriaRp.GetById(id);
        if(!existe.IsSuccess)
            return OperationResult<CategoriaDTO>.Failure(existe.Message);

        // tomamos la categoría que ya existe y le aplicamos los datos nuevos
        var categoria = existe.Data!;
        // ToDTO() crea un objeto NUEVO, así que guarda una copia de cómo estaba antes del cambio.
        var valorAnterior = categoria.ToDTO();//guarda la informacion vieja

        categoria.UpdateEntity(update);

        var resultado = await _CategoriaRp.Update(categoria);
        if(!resultado.IsSuccess)
            return OperationResult<CategoriaDTO>.Failure(resultado.Message);

        await _auditoria.Registrar("Categoria", categoria.ID, "Actualizar", valorAnterior, categoria.ToDTO());

        return OperationResult<CategoriaDTO>.Success(resultado.Data!.ToDTO());
    }
}
