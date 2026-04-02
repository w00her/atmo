using System.ComponentModel.DataAnnotations;

namespace Atmo.Api.Models;

public class UpdateCartItemDto
{
    [Range(0, 999)]
    public int Quantity { get; set; }
}