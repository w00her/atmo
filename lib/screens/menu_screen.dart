import 'package:flutter/material.dart';
import '../widgets/atmo_button.dart';
import 'login_screen.dart';
import 'register_screen.dart';
import 'home_screen.dart';
import 'package:flutter_svg/flutter_svg.dart';


class MenuScreen extends StatelessWidget {
  const MenuScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: SafeArea(
        child: Padding(
          padding: const EdgeInsets.symmetric(horizontal: 24),
          child: Column(
            mainAxisAlignment: MainAxisAlignment.center,
            children: [
              const SizedBox(height: 12),
              Column(
  children: [
    SvgPicture.asset(
      'assets/images/logo.svg',
      width: 100,
      height: 100,
    ),
    const SizedBox(height: 12),
    
  ],
),


              const SizedBox(height: 10),
             
              const SizedBox(height: 6),
              const Text(
                "Приєднуйся і слідкуй за бонусами\nта історією своїх витрат.",
                textAlign: TextAlign.center,
              ),
              const SizedBox(height: 26),

              AtmoButton(
                text: "Увійти",
                onPressed: () => Navigator.push(context, MaterialPageRoute(builder: (_) => const LoginScreen())),
              ),
              const SizedBox(height: 12),
              AtmoButton(
                text: "Зареєструватися",
                onPressed: () => Navigator.push(context, MaterialPageRoute(builder: (_) => const RegisterScreen())),
              ),
              const SizedBox(height: 18),
              AtmoButton(
                text: "Увійти як гість",
                outlined: true,
                onPressed: () => Navigator.pushReplacement(context, MaterialPageRoute(builder: (_) => const HomeScreen())),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
