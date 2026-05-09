using System;

namespace Atmo.Api.Data.Entities
{
    public class Product
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public decimal Price { get; set; }

        public decimal? OldPrice { get; set; }

        public string ImageUrl { get; set; } = "";

        public string? Description { get; set; }

        public string? Brand { get; set; }

        public string? Barcode { get; set; }

        public decimal Rating { get; set; } = 0;

        public int ReviewsCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string Category { get; set; } = null!;

        public string? Volume { get; set; }

        public List<string> Images { get; set; } = [];
<<<<<<< HEAD
=======

>>>>>>> d4252c4 (Add product images migration)
    }
}