import 'package:flutter/material.dart';
import 'package:flutter_svg/flutter_svg.dart';
import '../storage/token_storage.dart';
import 'home_screen.dart';
import 'menu_screen.dart';
import 'main_shell.dart';


class SplashScreen extends StatefulWidget {
  const SplashScreen({super.key});

  @override
  State<SplashScreen> createState() => _SplashScreenState();
}

class _SplashScreenState extends State<SplashScreen> {

  @override
  void initState() {
    super.initState();
    _startTimer();
  }

  Future<void> _startTimer() async {
    await Future.delayed(const Duration(seconds: 3));

    final token = await TokenStorage().read();

    if (!mounted) return;

    Navigator.pushReplacement(
      context,
      MaterialPageRoute(
        builder: (_) =>
            token == null ? const MenuScreen() : const MainShell(),
      ),
    );
  }

  @override
Widget build(BuildContext context) {
  return Scaffold(
    body: Center(
      child: Column(
        mainAxisSize: MainAxisSize.min,
        children: [
          SvgPicture.asset(
            'assets/images/logo.svg',
            width: 140,
            height: 140,
          ),
          const SizedBox(height: 16),
          const Text(
            "Atmo",
            style: TextStyle(
              fontSize: 28,
              fontWeight: FontWeight.w600,
              letterSpacing: 1,
              color: Color(0xFF7A5A3A),
            ),
          ),
        ],
      ),
    ),
  );
}
}
