namespace Atmo.Api.Models;

public class CreateProductReviewDto
{
    public Guid ProductId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int Rating { get; set; }

    public string Text { get; set; } = string.Empty;

    public List<string> Images { get; set; } = [];
}