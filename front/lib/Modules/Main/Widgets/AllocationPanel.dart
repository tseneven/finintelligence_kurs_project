import 'package:flutter/material.dart';
import 'package:atlas/Constants/ColorsApp.dart';
import 'package:atlas/Components/FinUi.dart';
import 'package:atlas/Modules/Main/Data/MainScreenData.dart';
import 'dart:math' as math;

class AllocationPanel extends StatelessWidget {
  const AllocationPanel({super.key});
  @override
  Widget build(BuildContext context) => FinPanel(
    child: Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text('Структура портфеля', style: finText(18, weight: FontWeight.w600)),
        const SizedBox(height: 4),
        Text(
          '6 активов · 3 класса',
          style: finText(12, color: ColorsApp.hintGrey),
        ),
        const SizedBox(height: 20),
        LayoutBuilder(
          builder: (context, box) => Row(
            children: [
              Semantics(
                label:
                    'Распределение стоимости по классам активов. Значения приведены рядом.',
                child: SizedBox.square(
                  dimension: box.maxWidth < 350 ? 92 : 120,
                  child: CustomPaint(painter: _AllocationPainter()),
                ),
              ),
              const SizedBox(width: 20),
              Expanded(
                child: Column(
                  children: [
                    for (final item in MainScreenData.allocations)
                      Padding(
                        padding: const EdgeInsets.symmetric(vertical: 8),
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.stretch,
                          children: [
                            Row(
                              children: [
                                Container(
                                  width: 7,
                                  height: 7,
                                  decoration: BoxDecoration(
                                    color: item.color,
                                    shape: BoxShape.circle,
                                  ),
                                ),
                                const SizedBox(width: 7),
                                Expanded(
                                  child: Text(item.name, style: finText(13)),
                                ),
                                Text(
                                  '${MainScreenData.percent(item.share, digits: 1)}%',
                                  style: finText(13, color: item.color),
                                ),
                              ],
                            ),
                            const SizedBox(height: 3),
                            Text(
                              '${finMoney(item.value)} ₽',
                              textAlign: TextAlign.right,
                              style: finText(12, color: ColorsApp.hintGrey),
                            ),
                          ],
                        ),
                      ),
                  ],
                ),
              ),
            ],
          ),
        ),
        const SizedBox(height: 16),
        Text(
          'Доли рассчитаны по текущей стоимости всех активов.',
          style: finText(12, color: ColorsApp.hintGrey),
        ),
      ],
    ),
  );
}

class _AllocationPainter extends CustomPainter {
  @override
  void paint(Canvas canvas, Size size) {
    final rect = Rect.fromLTWH(7, 7, size.width - 14, size.height - 14);
    var start = -math.pi / 2;
    for (final item in MainScreenData.allocations) {
      final angle = item.share / 100 * math.pi * 2;
      canvas.drawArc(
        rect,
        start,
        angle,
        false,
        Paint()
          ..style = PaintingStyle.stroke
          ..strokeWidth = 11
          ..color = item.color,
      );
      start += angle;
    }
  }

  @override
  bool shouldRepaint(covariant _AllocationPainter oldDelegate) => false;
}
