import 'package:flutter/material.dart';
import 'package:flutter_svg/flutter_svg.dart';

class ProductCard extends StatelessWidget {
  final String title;
  final String imageUrl;
  final double rating;
  final int reviewsCount;
  final double price;
  final double? oldPrice;
  final bool isFavorite;
  final VoidCallback? onFavoriteTap;
  final VoidCallback? onAddToCartTap;
  final VoidCallback? onTap;

  const ProductCard({
    super.key,
    required this.title,
    required this.imageUrl,
    required this.rating,
    required this.reviewsCount,
    required this.price,
    this.oldPrice,
    this.isFavorite = false,
    this.onFavoriteTap,
    this.onAddToCartTap,
    this.onTap,
  });

  static const String _heartIconPath = 'assets/images/icons/heart.svg';
  static const String _starIconPath = 'assets/images/icons/star.svg';
  static const String _bagIconPath = 'assets/images/icons/bag.svg';

  @override
  Widget build(BuildContext context) {
    final discountPercent = _calculateDiscountPercent(oldPrice, price);

    return GestureDetector(
      onTap: onTap,
      child: Container(
        padding: const EdgeInsets.all(8),
        decoration: BoxDecoration(
          color: Colors.white,
          borderRadius: BorderRadius.circular(12),
          border: Border.all(color: const Color(0xFFE8E3DC)),
        ),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Stack(
              children: [
                Container(
                  height: 120,
                  width: double.infinity,
                  decoration: BoxDecoration(
                    color: const Color(0xFFE7E3DE),
                    borderRadius: BorderRadius.circular(10),
                  ),
                  clipBehavior: Clip.antiAlias,
                  child: imageUrl.isEmpty
                      ? const Center(
                          child: Icon(
                            Icons.image_outlined,
                            color: Color(0xFFB5ADA3),
                            size: 34,
                          ),
                        )
                      : Image.network(
                          imageUrl,
                          fit: BoxFit.cover,
                          errorBuilder: (_, __, ___) => const Center(
                            child: Icon(
                              Icons.broken_image_outlined,
                              color: Color(0xFFB5ADA3),
                              size: 34,
                            ),
                          ),
                        ),
                ),
                Positioned(
                  top: 8,
                  right: 8,
                  child: InkWell(
                    onTap: onFavoriteTap,
                    borderRadius: BorderRadius.circular(20),
                    child: Container(
                      width: 28,
                      height: 28,
                      decoration: const BoxDecoration(
                        color: Colors.white,
                        shape: BoxShape.circle,
                      ),
                      alignment: Alignment.center,
                      child: SvgPicture.asset(
                        _heartIconPath,
                        width: 16,
                        height: 16,
                        colorFilter: ColorFilter.mode(
                          isFavorite ? Colors.black : Colors.black87,
                          BlendMode.srcIn,
                        ),
                      ),
                    ),
                  ),
                ),
              ],
            ),
            const SizedBox(height: 8),
            Text(
              title,
              maxLines: 2,
              overflow: TextOverflow.ellipsis,
              style: const TextStyle(
                fontSize: 12,
                height: 1.25,
                color: Color(0xFF2D241E),
              ),
            ),
            const SizedBox(height: 6),
            Row(
              children: [
                SvgPicture.asset(
                  _starIconPath,
                  width: 14,
                  height: 14,
                ),
                const SizedBox(width: 4),
                Text(
                  rating.toStringAsFixed(1),
                  style: const TextStyle(
                    fontSize: 11,
                    color: Color(0xFF7A7268),
                  ),
                ),
                const SizedBox(width: 6),
                Text(
                  '$reviewsCount',
                  style: const TextStyle(
                    fontSize: 11,
                    color: Color(0xFF7A7268),
                  ),
                ),
              ],
            ),
            const SizedBox(height: 6),
            if (oldPrice != null) ...[
              Row(
                children: [
                  Text(
                    '${oldPrice!.toStringAsFixed(0)}₴',
                    style: const TextStyle(
                      fontSize: 11,
                      color: Colors.grey,
                      decoration: TextDecoration.lineThrough,
                    ),
                  ),
                  if (discountPercent > 0) ...[
                    const SizedBox(width: 6),
                    Text(
                      '-$discountPercent%',
                      style: const TextStyle(
                        fontSize: 11,
                        fontWeight: FontWeight.w600,
                        color: Color(0xFFB56A4A),
                      ),
                    ),
                  ],
                ],
              ),
              const SizedBox(height: 2),
            ],
            Text(
              '${price.toStringAsFixed(0)}₴',
              style: const TextStyle(
                fontSize: 15,
                fontWeight: FontWeight.w700,
                color: Color(0xFF2D241E),
              ),
            ),
            const SizedBox(height: 8),
            SizedBox(
              width: double.infinity,
              child: ElevatedButton.icon(
                onPressed: onAddToCartTap,
                icon: SvgPicture.asset(
                  _bagIconPath,
                  width: 16,
                  height: 16,
                  colorFilter: const ColorFilter.mode(
                    Colors.white,
                    BlendMode.srcIn,
                  ),
                ),
                label: const Text('До кошика'),
                style: ElevatedButton.styleFrom(
                  backgroundColor: const Color(0xFF8B6B47),
                  foregroundColor: Colors.white,
                  elevation: 0,
                  padding: const EdgeInsets.symmetric(vertical: 10),
                  shape: RoundedRectangleBorder(
                    borderRadius: BorderRadius.circular(10),
                  ),
                  textStyle: const TextStyle(
                    fontSize: 12,
                    fontWeight: FontWeight.w600,
                  ),
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }

  int _calculateDiscountPercent(double? oldPrice, double currentPrice) {
    if (oldPrice == null || oldPrice <= currentPrice || oldPrice <= 0) {
      return 0;
    }
    return (((oldPrice - currentPrice) / oldPrice) * 100).round();
  }
}