import 'package:flutter/material.dart';

class CatalogScreen extends StatelessWidget {
  const CatalogScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF6F2ED),
      appBar: AppBar(
        title: const Text("Каталог"),
        backgroundColor: const Color(0xFFF6F2ED),
        elevation: 0,
      ),
      body: const Center(
        child: Text("Каталог (скоро буде)"),
      ),
    );
  }
}
