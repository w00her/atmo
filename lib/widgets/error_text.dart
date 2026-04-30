import 'package:flutter/material.dart';
import '../theme/app_theme.dart';

class ErrorText extends StatelessWidget {
  final String? text;
  const ErrorText(this.text, {super.key});

  @override
  Widget build(BuildContext context) {
    if (text == null || text!.trim().isEmpty) return const SizedBox.shrink();
    return Padding(
      padding: const EdgeInsets.only(top: 8),
      child: Text(
        text!,
        style: const TextStyle(color: AppTheme.danger, fontSize: 13),
      ),
    );
  }
}
