import 'package:flutter/material.dart';

class AppTheme {
  // Цвета под макеты (бежевый фон + коричневые кнопки)
  static const Color bg = Color(0xFFF6F1EC);
  static const Color primaryBrown = Color(0xFF6B4F3A);
  static const Color primaryBrownDark = Color(0xFF5A3F2E);
  static const Color inputBorder = Color(0xFFB8A89B);
  static const Color inputFill = Color(0xFFFDFBF9);
  static const Color textMain = Color(0xFF2B2B2B);
  static const Color hint = Color(0xFF9A8F86);
  static const Color danger = Color(0xFFD64545);

  static ThemeData light() {
    final base = ThemeData.light(useMaterial3: true);

    return base.copyWith(
      scaffoldBackgroundColor: bg,
      colorScheme: base.colorScheme.copyWith(
        primary: primaryBrown,
        secondary: primaryBrown,
        surface: bg,
      ),
      textTheme: base.textTheme.apply(
        bodyColor: textMain,
        displayColor: textMain,
      ),
      snackBarTheme: const SnackBarThemeData(
        behavior: SnackBarBehavior.floating,
      ),
    );
  }
}
