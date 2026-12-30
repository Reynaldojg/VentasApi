using System;
using VentasApi.Models;
using VentasApi.Operations;
using VentasApi.Repository.IRepository.IRepositoryBase;

namespace VentasApi.Repository.IRepository;

public interface IClienteRepository : IRepositoryBase<Cliente>
{
    Task<bool> ExisteCedula(string cedula);
    Task<bool> ExisteEmail(string  email);
}