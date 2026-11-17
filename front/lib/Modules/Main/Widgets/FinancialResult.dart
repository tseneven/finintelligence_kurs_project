import 'package:flutter/material.dart';
import 'package:atlas/Constants/ColorsApp.dart';
import 'package:atlas/Components/FinUi.dart';
import 'package:atlas/Modules/Main/Data/MainScreenData.dart';

class FinancialResult extends StatelessWidget {
  const FinancialResult({super.key, required this.period});
  final int period;
  @override
  Widget build(BuildContext context) {
    final r = MainScreenData.result(period);
    final metrics = [
      (
        title: 'Изменение цены',
        value: '${MainScreenData.signedMoney(r.marketChange)} ₽',
        note: 'Текущая − начальная стоимость',
        color: finResultColor(r.marketChange),
      ),
      (
        title: 'Дивиденды',
        value: '+${finMoney(r.dividends)} ₽',
        note: 'Получено за выбранный период',
        color: ColorsApp.textBlue,
      ),
      (
        title: 'Купоны',
        value: '+${finMoney(r.coupons)} ₽',
        note: 'Получено за выбранный период',
        color: ColorsApp.purple,
      ),
      (
        title: 'Комиссии и налоги',
        value:
            '${r.fees + r.taxes == 0 ? '' : '−'}${finMoney(r.fees + r.taxes)} ₽',
        note: 'Комиссии ${finMoney(r.fees)} · налоги ${finMoney(r.taxes)}',
        color: ColorsApp.textWhiteGrey,
      ),
    ];
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        const SizedBox(height: 4),
        Text(
          'Из чего сложился результат',
          style: finText(18, weight: FontWeight.w600),
        ),
        const SizedBox(height: 4),
        Text(
          '${MainScreenData.periodNames[period]} · ${MainScreenData.periodRange(period)}',
          style: finText(12, color: ColorsApp.hintGrey),
        ),
        const SizedBox(height: 12),
        LayoutBuilder(
          builder: (context, box) {
            final columns = box.maxWidth >= 1000
                ? 4
                : box.maxWidth >= 560
                ? 2
                : 1;
            final width = (box.maxWidth - 12 * (columns - 1)) / columns;
            return Wrap(
              spacing: 12,
              runSpacing: 12,
              children: [
                for (final m in metrics)
                  SizedBox(
                    width: width,
                    child: FinPanel(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text(
                            m.title,
                            style: finText(13, color: ColorsApp.textWhiteGrey),
                          ),
                          const SizedBox(height: 10),
                          Text(
                            m.value,
                            style: finText(
                              24,
                              color: m.color,
                              weight: FontWeight.w600,
                            ),
                          ),
                          const SizedBox(height: 8),
                          Text(
                            m.note,
                            style: finText(12, color: ColorsApp.hintGrey),
                          ),
                        ],
                      ),
                    ),
                  ),
              ],
            );
          },
        ),
        const SizedBox(height: 10),
        ExpansionTile(
          tilePadding: EdgeInsets.zero,
          childrenPadding: const EdgeInsets.only(bottom: 12),
          title: Text(
            'Как рассчитана доходность ${MainScreenData.signedPercent(r.percent)}',
            style: finText(13, color: ColorsApp.textBlue),
          ),
          children: [
            Text(
              'Результат = изменение цены + дивиденды + купоны − комиссии − налоги.\n'
              'Доходность = результат / стоимость активов в начале периода (${finMoney(r.startValue)} ₽) × 100%.\n'
              'В расчёте нет пополнений и выводов капитала. Полученные выплаты не реинвестируются. Будущие выплаты в результат не входят.',
              style: finText(13, color: ColorsApp.textWhiteGrey),
            ),
          ],
        ),
      ],
    );
  }
}
