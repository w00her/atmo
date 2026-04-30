import 'package:flutter/material.dart';
import '../widgets/atmo_button.dart';
import 'login_screen.dart';
import 'package:flutter_svg/flutter_svg.dart';


class ConfirmEmailScreen extends StatelessWidget {
  final String email;
  const ConfirmEmailScreen({super.key, required this.email});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: SafeArea(
        child: Padding(
          padding: const EdgeInsets.symmetric(horizontal: 24),
          child: Column(
            mainAxisAlignment: MainAxisAlignment.center,
            children: [
              const Text("Підтвердження", style: TextStyle(fontSize: 22, fontWeight: FontWeight.w700)),
              const SizedBox(height: 10),
              Text(
                "Ми надіслали лист для підтвердження особи на вашу електронну адресу:\n$email\n\nПерейдіть за посиланням у листі, щоб продовжити.",
                textAlign: TextAlign.center,
              ),
              const SizedBox(height: 18),
              const CircularProgressIndicator(),
              const SizedBox(height: 24),
              AtmoButton(
                text: "Я підтвердив email",
                onPressed: () => Navigator.pushReplacement(
                  context,
                  MaterialPageRoute(builder: (_) => const LoginScreen()),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
