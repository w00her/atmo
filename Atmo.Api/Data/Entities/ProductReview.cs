using System;

namespace Atmo.Api.Data.Entities
{
    public class ProductReview
    {
        public Guid Id { get; set; }

        public Guid ProductId { get; set; }

        public Product Product { get; set; } = null!;

        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;

        public int Rating { get; set; }

        public string Text { get; set; } = null!;

        public List<string> Images { get; set; } = new();

        public int LikesCount { get; set; } = 0;

        public int DislikesCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } =
            DateTime.UtcNow;
    }
}