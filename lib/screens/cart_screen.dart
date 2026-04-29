import 'package:flutter/material.dart';

class CartScreen extends StatelessWidget {
  const CartScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF6F2ED),
      appBar: AppBar(
        title: const Text("Кошик"),
        backgroundColor: const Color(0xFFF6F2ED),
        elevation: 0,
      ),
      body: const Center(
        child: Text("Кошик порожній"),
      ),
    );
  }
}
