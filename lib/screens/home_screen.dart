import 'package:flutter/material.dart';
import 'package:flutter_svg/flutter_svg.dart';
import '../widgets/product_card.dart';

class HomeScreen extends StatelessWidget {
  const HomeScreen({super.key});

  static const String _scanIconPath = 'assets/images/icons/scan.svg';
  static const String _bellIconPath = 'assets/images/icons/bell.svg';
  static const String _heartIconPath = 'assets/images/icons/heart.svg';

  @override
  Widget build(BuildContext context) {
    final newProducts = [
      {
        'title': 'Шампунь для волосся La Future Intense',
        'imageUrl': '',
        'rating': 4.8,
        'reviewsCount': 153,
        'price': 149.0,
        'oldPrice': 199.0,
        'isFavorite': true,
      },
      {
        'title': 'Шампунь для волосся La Future Intense 1000 г',
        'imageUrl': '',
        'rating': 4.6,
        'reviewsCount': 23,
        'price': 119.0,
        'oldPrice': 149.0,
        'isFavorite': true,
      },
    ];

    final viewedProducts = [
      {
        'title': 'Шампунь для волосся La Future Intense',
        'imageUrl': '',
        'rating': 4.8,
        'reviewsCount': 153,
        'price': 149.0,
        'oldPrice': null,
        'isFavorite': false,
      },
      {
        'title': 'Відбілювач для тканин Chisto 1 кг',
        'imageUrl': '',
        'rating': 4.7,
        'reviewsCount': 153,
        'price': 149.0,
        'oldPrice': null,
        'isFavorite': false,
      },
    ];

    final wishlistProducts = [
      {
        'title': 'Шампунь для волосся La Future Intense',
        'imageUrl': '',
        'rating': 4.8,
        'reviewsCount': 153,
        'price': 149.0,
        'oldPrice': null,
        'isFavorite': true,
      },
      {
        'title': 'Шампунь для волосся La Future Intense 1000 г',
        'imageUrl': '',
        'rating': 4.8,
        'reviewsCount': 153,
        'price': 149.0,
        'oldPrice': null,
        'isFavorite': true,
      },
      {
        'title': 'Шампунь для волосся La Future Intense',
        'imageUrl': '',
        'rating': 4.8,
        'reviewsCount': 153,
        'price': 149.0,
        'oldPrice': null,
        'isFavorite': true,
      },
      {
        'title': 'Шампунь для волосся La Future Intense 1000 г',
        'imageUrl': '',
        'rating': 4.8,
        'reviewsCount': 153,
        'price': 149.0,
        'oldPrice': null,
        'isFavorite': true,
      },
    ];

    return Scaffold(
      backgroundColor: const Color(0xFFF6F2ED),
      body: SafeArea(
        child: ListView(
          padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
          children: [
            Row(
              children: [
                _circleIcon(_scanIconPath),
                const SizedBox(width: 8),
                Expanded(child: _searchBar()),
                const SizedBox(width: 8),
                _circleIcon(_bellIconPath),
                const SizedBox(width: 8),
                _circleIcon(_heartIconPath),
              ],
            ),
            const SizedBox(height: 12),
            Row(
              children: [
                Expanded(child: _pillButton(text: 'Бонуси')),
                const SizedBox(width: 10),
                Expanded(child: _pillButton(text: 'Карта лояльності')),
              ],
            ),
            const SizedBox(height: 12),
            _cardPlaceholder(height: 150),
            const SizedBox(height: 10),
            Row(
              mainAxisAlignment: MainAxisAlignment.center,
              children: List.generate(
                4,
                (i) => Container(
                  margin: const EdgeInsets.symmetric(horizontal: 3),
                  width: i == 1 ? 10 : 6,
                  height: 6,
                  decoration: BoxDecoration(
                    color: i == 1 ? Colors.black54 : Colors.black26,
                    borderRadius: BorderRadius.circular(99),
                  ),
                ),
              ),
            ),
            const SizedBox(height: 14),
            _sectionTitle('Новинки'),
            const SizedBox(height: 10),
            _twoCardsRow(newProducts),
            const SizedBox(height: 16),
            Row(
              mainAxisAlignment: MainAxisAlignment.spaceBetween,
              children: [
                _sectionTitle('Топ тижня'),
                TextButton(
                  onPressed: () {},
                  child: const Text('Більше'),
                ),
              ],
            ),
            const SizedBox(height: 10),
            _twoCardsRow(viewedProducts),
            const SizedBox(height: 16),
            Row(
              children: [
                _sectionTitle('Переглянуті товари'),
                const SizedBox(width: 6),
                const Icon(Icons.chevron_right, size: 18),
              ],
            ),
            const SizedBox(height: 10),
            _twoCardsRow(viewedProducts),
            const SizedBox(height: 16),
            _sectionTitle('Список бажань'),
            const SizedBox(height: 10),
            GridView.builder(
              itemCount: wishlistProducts.length,
              shrinkWrap: true,
              physics: const NeverScrollableScrollPhysics(),
              gridDelegate: const SliverGridDelegateWithFixedCrossAxisCount(
                crossAxisCount: 2,
                crossAxisSpacing: 12,
                mainAxisSpacing: 12,
                mainAxisExtent: 260,
              ),
              itemBuilder: (context, index) {
                final product = wishlistProducts[index];
                return ProductCard(
                  title: product['title'] as String,
                  imageUrl: product['imageUrl'] as String,
                  rating: product['rating'] as double,
                  reviewsCount: product['reviewsCount'] as int,
                  price: product['price'] as double,
                  oldPrice: product['oldPrice'] as double?,
                  isFavorite: product['isFavorite'] as bool,
                  onFavoriteTap: () {
                    debugPrint('Favorite tapped');
                  },
                  onAddToCartTap: () {
                    debugPrint('Add to cart tapped');
                  },
                  onTap: () {
                    debugPrint('Product tapped');
                  },
                );
              },
            ),
            const SizedBox(height: 18),
          ],
        ),
      ),
    );
  }

  Widget _twoCardsRow(List<Map<String, Object?>> products) {
    return Row(
      children: [
        Expanded(child: _buildProductCard(products[0])),
        const SizedBox(width: 12),
        Expanded(child: _buildProductCard(products[1])),
      ],
    );
  }

  Widget _buildProductCard(Map<String, Object?> product) {
    return ProductCard(
      title: product['title'] as String,
      imageUrl: product['imageUrl'] as String,
      rating: product['rating'] as double,
      reviewsCount: product['reviewsCount'] as int,
      price: product['price'] as double,
      oldPrice: product['oldPrice'] as double?,
      isFavorite: product['isFavorite'] as bool,
      onFavoriteTap: () {
        debugPrint('Favorite tapped');
      },
      onAddToCartTap: () {
        debugPrint('Add to cart tapped');
      },
      onTap: () {
        debugPrint('Product tapped');
      },
    );
  }

  Widget _searchBar() {
    return Container(
      height: 34,
      padding: const EdgeInsets.symmetric(horizontal: 12),
      decoration: BoxDecoration(
        color: const Color(0xFFEAE3DA),
        borderRadius: BorderRadius.circular(18),
      ),
      alignment: Alignment.centerLeft,
      child: const Text(
        'Пошук Atmo',
        style: TextStyle(
          color: Colors.black45,
          fontSize: 13,
        ),
      ),
    );
  }

  Widget _pillButton({required String text}) {
    return Container(
      height: 40,
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(14),
        border: Border.all(color: const Color(0xFFD8CFC4)),
      ),
      alignment: Alignment.center,
      child: Text(
        text,
        style: const TextStyle(fontWeight: FontWeight.w600),
      ),
    );
  }

  Widget _circleIcon(String iconPath) {
    return Container(
      width: 34,
      height: 34,
      decoration: BoxDecoration(
        color: const Color(0xFFEAE3DA),
        borderRadius: BorderRadius.circular(99),
      ),
      padding: const EdgeInsets.all(8),
      child: SvgPicture.asset(
        iconPath,
        colorFilter: const ColorFilter.mode(
          Colors.black87,
          BlendMode.srcIn,
        ),
      ),
    );
  }

  Widget _cardPlaceholder({required double height}) {
    return Container(
      height: height,
      decoration: BoxDecoration(
        color: const Color(0xFFE2DED8),
        borderRadius: BorderRadius.circular(14),
      ),
    );
  }

  Widget _sectionTitle(String text) {
    return Text(
      text,
      style: const TextStyle(
        fontSize: 14,
        fontWeight: FontWeight.w700,
        color: Color(0xFF2D241E),
      ),
    );
  }
}