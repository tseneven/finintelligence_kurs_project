import 'package:flutter/material.dart';
import 'package:atlas/Constants/ColorsApp.dart';
import 'package:atlas/Components/FinUi.dart';
import 'package:atlas/Modules/Main/Data/MainScreenData.dart';

class MarketTicker extends StatelessWidget {
  const MarketTicker({super.key});
  @override
  Widget build(BuildContext context) => Wrap(
    spacing: 24,
    runSpacing: 10,
    children: [
      Text('Рынок', style: finText(12, color: ColorsApp.hintGrey)),
      for (final quote in MainScreenData.marketQuotes)
        Text.rich(
          TextSpan(
            children: [
              TextSpan(
                text: '${quote.$1}  ${quote.$2}  ',
                style: finText(12, color: ColorsApp.textWhiteGrey),
              ),
              TextSpan(
                text: quote.$3,
                style: finText(
                  12,
                  color: quote.$3.startsWith('−')
                      ? ColorsApp.negative
                      : ColorsApp.green,
                ),
              ),
            ],
          ),
        ),
    ],
  );
}
