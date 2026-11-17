import 'package:flutter/material.dart';
import 'package:atlas/Constants/ColorsApp.dart';
import 'package:atlas/Components/FinUi.dart';
import 'package:atlas/Modules/Main/Data/MainScreenData.dart';

class PayoutsPanel extends StatelessWidget {
  const PayoutsPanel({super.key, required this.showInfo});
  final void Function(String, String) showInfo;
  @override
  Widget build(BuildContext context) => FinPanel(
    child: Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text('Ближайшие выплаты', style: finText(18, weight: FontWeight.w600)),
        const SizedBox(height: 4),
        Text(
          'Ноябрь · ${finMoney(MainScreenData.totalPayouts)} ₽ до налогов',
          style: finText(12, color: ColorsApp.purple),
        ),
        const SizedBox(height: 14),
        for (final p in MainScreenData.payouts)
          Padding(
            padding: const EdgeInsets.symmetric(vertical: 10),
            child: Row(
              children: [
                Container(
                  width: 34,
                  height: 36,
                  alignment: Alignment.center,
                  decoration: BoxDecoration(
                    color: p.color.withValues(alpha: 0.1),
                    borderRadius: BorderRadius.circular(5),
                  ),
                  child: Text(p.code, style: finText(12, color: p.color)),
                ),
                const SizedBox(width: 10),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(p.name, style: finText(14)),
                      Text(
                        '${p.kind} · ${p.day} ноя.',
                        style: finText(12, color: ColorsApp.hintGrey),
                      ),
                    ],
                  ),
                ),
                Text(
                  '+${finMoney(p.amount)} ₽',
                  style: finText(14, color: ColorsApp.green),
                ),
              ],
            ),
          ),
        const Divider(),
        TextButton.icon(
          onPressed: () =>
              showInfo('Прогноз выплат', MainScreenData.payoutCalendar),
          icon: const Icon(Icons.calendar_month_outlined, size: 18),
          label: const Text('Прогноз · 3 выплаты'),
        ),
      ],
    ),
  );
}
