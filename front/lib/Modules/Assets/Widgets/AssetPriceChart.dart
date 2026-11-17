import 'package:atlas/Components/FinUi.dart';
import 'package:atlas/Components/PriceHistoryChart.dart';
import 'package:atlas/Constants/ColorsApp.dart';
import 'package:atlas/Modules/Assets/Data/AssetPriceHistory.dart';
import 'package:atlas/Modules/Assets/Data/AssetRepository.dart';
import 'package:atlas/Modules/Main/Data/MainScreenData.dart';
import 'package:flutter/material.dart';

class AssetPriceChart extends StatefulWidget {
  const AssetPriceChart({super.key, required this.asset});
  final AssetInstrument asset;
  @override
  State<AssetPriceChart> createState() => _AssetPriceChartState();
}

class _AssetPriceChartState extends State<AssetPriceChart> {
  int _period = 2;
  @override
  Widget build(BuildContext context) {
    final points = AssetPriceHistory.points(widget.asset, _period);
    final change = (points.last.value / points.first.value - 1) * 100;
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        const Divider(height: 32, color: ColorsApp.borderGrey),
        Wrap(
          crossAxisAlignment: WrapCrossAlignment.center,
          spacing: 12,
          runSpacing: 6,
          children: [
            Text(
              'История котировки',
              style: finText(15, weight: FontWeight.w500),
            ),
            Text(
              MainScreenData.signedPercent(change),
              style: finText(13, color: finResultColor(change)),
            ),
          ],
        ),
        const SizedBox(height: 12),
        Wrap(
          spacing: 6,
          runSpacing: 6,
          children: [
            for (final entry in MainScreenData.periods.asMap().entries)
              Semantics(
                label: MainScreenData.periodNames[entry.key],
                selected: _period == entry.key,
                child: ChoiceChip(
                  label: Text(entry.value),
                  selected: _period == entry.key,
                  showCheckmark: false,
                  side: BorderSide(
                    color: _period == entry.key
                        ? ColorsApp.accentBlue
                        : ColorsApp.borderGrey,
                  ),
                  color: WidgetStateProperty.resolveWith(
                    (states) => states.contains(WidgetState.selected)
                        ? ColorsApp.accentBlue.withValues(alpha: 0.18)
                        : ColorsApp.backgroundBlack,
                  ),
                  labelStyle: finText(
                    12,
                    color: _period == entry.key
                        ? ColorsApp.textBlue
                        : ColorsApp.textWhiteGrey,
                  ),
                  onSelected: (_) => setState(() => _period = entry.key),
                ),
              ),
          ],
        ),
        const SizedBox(height: 10),
        Text(
          '${MainScreenData.dateLabel(points.first.date, year: true)} — ${MainScreenData.dateLabel(points.last.date, year: true)}',
          style: finText(12, color: ColorsApp.hintGrey),
        ),
        const SizedBox(height: 12),
        SizedBox(
          height: 230,
          child: PriceHistoryChart(
            key: ValueKey('${widget.asset.id}-$_period'),
            points: points,
            intraday: _period == 0,
            showYear: _period >= 4,
            decimals: 2,
            currency: widget.asset.currency,
            description: 'График цены ${widget.asset.name}',
          ),
        ),
        const SizedBox(height: 8),
        Text(
          'История цены одной единицы актива.',
          style: finText(12, color: ColorsApp.hintGrey),
        ),
      ],
    );
  }
}
