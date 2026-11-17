import 'package:flutter/material.dart';
import 'package:atlas/Constants/ColorsApp.dart';
import 'package:atlas/Components/FinUi.dart';
import 'package:atlas/Modules/Main/Data/MainScreenData.dart';
import 'package:atlas/Components/PriceHistoryChart.dart';

class PortfolioOverview extends StatelessWidget {
  const PortfolioOverview({
    super.key,
    required this.period,
    required this.onPeriodChanged,
  });
  final int period;
  final ValueChanged<int> onPeriodChanged;
  @override
  Widget build(BuildContext context) {
    final r = MainScreenData.result(period);
    return FinPanel(
      child: LayoutBuilder(
        builder: (context, box) {
          final compact = box.maxWidth < 600;
          return Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(
                'Стоимость портфеля',
                style: finText(14, color: ColorsApp.textWhiteGrey),
              ),
              const SizedBox(height: 6),
              Text(
                '${finMoney(MainScreenData.portfolioValue)} ₽',
                style: finText(compact ? 32 : 38, weight: FontWeight.w600),
              ),
              const SizedBox(height: 12),
              Wrap(
                spacing: 10,
                runSpacing: 6,
                crossAxisAlignment: WrapCrossAlignment.center,
                children: [
                  Text(
                    '${MainScreenData.signedMoney(r.net)} ₽',
                    style: finText(
                      20,
                      color: finResultColor(r.net),
                      weight: FontWeight.w600,
                    ),
                  ),
                  finTag(
                    MainScreenData.signedPercent(r.percent),
                    finResultColor(r.net),
                  ),
                  Text(
                    'чистый результат · ${MainScreenData.periodNames[period].toLowerCase()}',
                    style: finText(13, color: ColorsApp.textWhiteGrey),
                  ),
                ],
              ),
              const SizedBox(height: 20),
              Wrap(
                spacing: 6,
                runSpacing: 6,
                children: [
                  for (final entry in MainScreenData.periods.asMap().entries)
                    Semantics(
                      selected: period == entry.key,
                      label: MainScreenData.periodNames[entry.key],
                      child: ChoiceChip(
                        label: Text(entry.value),
                        selected: period == entry.key,
                        showCheckmark: false,
                        color: WidgetStateProperty.resolveWith(
                          (states) => states.contains(WidgetState.selected)
                              ? ColorsApp.accentBlue.withValues(alpha: 0.18)
                              : ColorsApp.backgroundBlack,
                        ),
                        onSelected: (_) => onPeriodChanged(entry.key),
                        selectedColor: ColorsApp.accentBlue.withValues(
                          alpha: 0.18,
                        ),
                        labelStyle: finText(
                          13,
                          color: period == entry.key
                              ? ColorsApp.textBlue
                              : ColorsApp.textWhiteGrey,
                        ),
                        side: BorderSide(
                          color: period == entry.key
                              ? ColorsApp.accentBlue
                              : ColorsApp.borderGrey,
                        ),
                      ),
                    ),
                ],
              ),
              const SizedBox(height: 12),
              Text(
                MainScreenData.periodRange(period),
                style: finText(12, color: ColorsApp.hintGrey),
              ),
              const SizedBox(height: 16),
              SizedBox(
                height: compact ? 200 : 230,
                child: PriceHistoryChart(
                  key: ValueKey(period),
                  points: MainScreenData.chartPoints(period),
                  intraday: period == 0,
                  showYear: period >= 4,
                ),
              ),
              const SizedBox(height: 12),
              Text(
                'График показывает стоимость активов. Полученные выплаты учтены в результате ниже.',
                style: finText(12, color: ColorsApp.hintGrey),
              ),
            ],
          );
        },
      ),
    );
  }
}
