using System.ComponentModel.DataAnnotations;
using PlatformService.Models;

namespace PlatformService.DTOs;

public record PlatformCreateDto([Required] string Name, [Required] string Publisher, [Required] string Cost)
{
    public Platform MapToModel() => new()
    {
        Name = Name,
        Publisher = Publisher,
        Cost = Cost
    };
}