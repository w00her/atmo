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

        /// <summary>
        /// 1 - 5
        /// </summary>
        public int Rating { get; set; }

        public string Text { get; set; } = null!;

        /// <summary>
        /// Список фото отзыва
        /// </summary>
        public List<string> Images { get; set; } = new();

        /// <summary>
        /// Полезный отзыв
        /// </summary>
        public int LikesCount { get; set; } = 0;

        /// <summary>
        /// Не полезный отзыв
        /// </summary>
        public int DislikesCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } =
            DateTime.UtcNow;
    }
}