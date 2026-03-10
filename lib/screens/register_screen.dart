import 'package:flutter/material.dart';
import '../services/auth_service.dart';
import '../widgets/atmo_button.dart';
import '../widgets/atmo_input.dart';
import '../widgets/error_text.dart';
import 'thanks_screen.dart';
import 'main_shell.dart';


class RegisterScreen extends StatefulWidget {
  const RegisterScreen({super.key});

  @override
  State<RegisterScreen> createState() => _RegisterScreenState();
}

class _RegisterScreenState extends State<RegisterScreen> {
  final _email = TextEditingController();
  final _password = TextEditingController();
  final _repeat = TextEditingController();

  String? _error;
  bool _loading = false;

  bool _validPassword(String p) {
    final hasMin = p.length >= 8;
    final hasDigit = RegExp(r'\d').hasMatch(p);
    final hasSpecial = RegExp(r'[!@#$%^&*(),.?":{}|<>_\-\\/\[\]=+;]').hasMatch(p);
    return hasMin && hasDigit && hasSpecial;
  }

  Future<void> _register() async {
    setState(() {
      _error = null;
      _loading = true;
    });

    final email = _email.text.trim();
    final p1 = _password.text;
    final p2 = _repeat.text;

    if (email.isEmpty) {
      setState(() {
        _error = "Введіть email.";
        _loading = false;
      });
      return;
    }

    if (!_validPassword(p1)) {
      setState(() {
        _error = "Пароль має бути 8+ символів і містити цифру та спецсимвол.";
        _loading = false;
      });
      return;
    }

    if (p1 != p2) {
      setState(() {
        _error = "Паролі не співпадають.";
        _loading = false;
      });
      return;
    }

    try {
      await AuthService().register(email, p1);

      if (!mounted) return;
      Navigator.pushReplacement(
        context,
        MaterialPageRoute(builder: (_) => ThanksScreen(email: email)),
      );
    } catch (e) {
      setState(() => _error = e.toString().replaceFirst("Exception: ", ""));
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  @override
  void dispose() {
    _email.dispose();
    _password.dispose();
    _repeat.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF6F2ED),
      body: SafeArea(
        child: Column(
          children: [
            const SizedBox(height: 12),

            // back arrow
            Row(
              children: [
                IconButton(
                  onPressed: () => Navigator.pop(context),
                  icon: const Icon(Icons.arrow_back),
                ),
              ],
            ),

            // centered content
            Expanded(
              child: Center(
                child: Padding(
                  padding: const EdgeInsets.symmetric(horizontal: 24),
                  child: SingleChildScrollView(
                    child: Column(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        const Text(
                          "Реєстрація",
                          style: TextStyle(fontSize: 22, fontWeight: FontWeight.w700),
                        ),
                        const SizedBox(height: 6),
                        const Text(
                          "Введіть вашу електронну пошту та створіть пароль",
                          textAlign: TextAlign.center,
                        ),
                        const SizedBox(height: 16),

                        AtmoInput(
                          controller: _email,
                          hintText: "Пошта",
                          keyboardType: TextInputType.emailAddress,
                        ),
                        const SizedBox(height: 10),

                        AtmoInput(
                          controller: _password,
                          hintText: "Пароль",
                          obscureText: true,
                        ),
                        const SizedBox(height: 10),

                        AtmoInput(
                          controller: _repeat,
                          hintText: "Повторіть пароль",
                          obscureText: true,
                        ),

                        ErrorText(_error),
                        const SizedBox(height: 18),

                        SizedBox(
                          width: double.infinity,
                          child: AtmoButton(
                            text: "Зареєструватися",
                            onPressed: _loading ? null : _register,
                            isLoading: _loading,
                          ),
                        ),
                      ],
                    ),
                  ),
                ),
              ),
            ),

            const SizedBox(height: 24),
          ],
        ),
      ),
    );
  }
}
