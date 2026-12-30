using System;
using System.ComponentModel.DataAnnotations;

namespace VentasApi.Models.DTOS.ClienteDTO;

public class PatchClienteDTO
{
    [MaxLength(100)]
    public string? Nombre {get; set;}
    [MaxLength(100)]
    public string? Apellido {get; set;}
    [MaxLength(20)]
    public string? Cedula {get; set;}
    [MaxLength(150)]
    [EmailAddress(ErrorMessage = "El email no es válido")]
    public string? Email {get; set;}
    [Phone(ErrorMessage = "El numero no es valido")]
    public string? Telefono {get; set;}
    [MaxLength(200)]
    public string? Direccion {get; set;}

}
