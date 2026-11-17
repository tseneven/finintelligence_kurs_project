import 'package:flutter/material.dart';
import 'package:atlas/Constants/ColorsApp.dart';
import 'package:atlas/Modules/Main/Data/MainScreenData.dart';
import 'package:google_fonts/google_fonts.dart';

TextStyle finText(
  double size, {
  Color? color,
  FontWeight weight = FontWeight.w400,
  bool mono = false,
}) => (mono ? GoogleFonts.jetBrainsMono : GoogleFonts.inter)(
  fontSize: size,
  color: color ?? ColorsApp.textWhite,
  fontWeight: weight,
  height: 1.4,
);
String finMoney(num value) => MainScreenData.money(value);
Color finResultColor(num value) =>
    value < 0 ? ColorsApp.negative : ColorsApp.green;

class FinPanel extends StatelessWidget {
  const FinPanel({super.key, required this.child});
  final Widget child;
  @override
  Widget build(BuildContext context) => Container(
    width: double.infinity,
    padding: const EdgeInsets.all(20),
    decoration: BoxDecoration(
      color: ColorsApp.surface,
      border: Border.all(color: ColorsApp.borderGrey),
      borderRadius: BorderRadius.circular(6),
    ),
    child: child,
  );
}

Widget finTag(String text, Color color) => Container(
  padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
  decoration: BoxDecoration(
    color: color.withValues(alpha: 0.1),
    borderRadius: BorderRadius.circular(4),
  ),
  child: Text(text, style: finText(12, color: color)),
);
