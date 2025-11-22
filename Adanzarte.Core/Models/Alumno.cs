namespace Adanzarte.Core.Models;
using System;

public class Alumno
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public DateTime FechaAlta { get; set; } = DateTime.UtcNow;
}