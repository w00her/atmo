import 'package:flutter/material.dart';
import '../theme/app_theme.dart';

class AtmoButton extends StatelessWidget {
  final String text;
  final VoidCallback? onPressed;
  final bool isLoading;
  final bool outlined;

  const AtmoButton({
    super.key,
    required this.text,
    required this.onPressed,
    this.isLoading = false,
    this.outlined = false,
  });

  @override
  Widget build(BuildContext context) {
    final disabled = onPressed == null || isLoading;

    final style = OutlinedButton.styleFrom(
      minimumSize: const Size.fromHeight(48),
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
      side: BorderSide(
        color: disabled ? AppTheme.inputBorder : AppTheme.primaryBrown,
        width: 1,
      ),
      foregroundColor: disabled ? AppTheme.hint : AppTheme.primaryBrown,
    );

    final filledStyle = FilledButton.styleFrom(
      minimumSize: const Size.fromHeight(48),
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
      backgroundColor: disabled ? AppTheme.inputBorder : AppTheme.primaryBrown,
      foregroundColor: Colors.white,
    );

    final child = isLoading
        ? const SizedBox(
            height: 18,
            width: 18,
            child: CircularProgressIndicator(strokeWidth: 2),
          )
        : Text(text, style: const TextStyle(fontSize: 16, fontWeight: FontWeight.w600));

    return outlined
        ? OutlinedButton(onPressed: disabled ? null : onPressed, style: style, child: child)
        : FilledButton(onPressed: disabled ? null : onPressed, style: filledStyle, child: child);
  }
}
